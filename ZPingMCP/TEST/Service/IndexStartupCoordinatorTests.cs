using ZPingMCP.Server.IndexRuntime.Abstractions;
using ZPingMCP.Server.IndexRuntime.Models;
using ZPingMCP.Server.Service;

namespace ZPingMCP.Tests.Service;

public class IndexStartupCoordinatorTests
{
    [Fact]
    public async Task InitializeAsync_StartsAllIndexes_AndWaitsForTheirCompletion()
    {
        var firstCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var secondCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var cancellation = new CancellationTokenSource();
        var firstStarted = false;
        var secondStarted = false;
        var coordinator = new IndexStartupCoordinator(
        [
            new StubRuntime("first", token =>
            {
                Assert.Equal(cancellation.Token, token);
                firstStarted = true;
                return firstCompletion.Task;
            }),
            new StubRuntime("second", token =>
            {
                Assert.Equal(cancellation.Token, token);
                secondStarted = true;
                return secondCompletion.Task;
            })
        ]);

        var initialization = coordinator.InitializeAsync(cancellation.Token);

        Assert.True(firstStarted);
        Assert.True(secondStarted);
        Assert.False(initialization.IsCompleted);
        firstCompletion.SetResult();
        Assert.False(initialization.IsCompleted);
        secondCompletion.SetResult();
        await initialization.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InitializeAsync_PropagatesFailures_WithoutSkippingOtherIndexes(bool throwSynchronously)
    {
        var otherStarted = false;
        var coordinator = new IndexStartupCoordinator(
        [
            new StubRuntime("failed", _ =>
            {
                if (throwSynchronously)
                {
                    throw new InvalidOperationException("Failed index.");
                }

                return Task.FromException(new InvalidOperationException("Failed index."));
            }),
            new StubRuntime("other", _ =>
            {
                otherStarted = true;
                return Task.CompletedTask;
            })
        ]);

        await Assert.ThrowsAsync<InvalidOperationException>(() => coordinator.InitializeAsync());

        Assert.True(otherStarted);
    }

    [Fact]
    public void Constructor_RejectsDuplicateIndexIds()
    {
        Assert.Throws<InvalidOperationException>(() => new IndexStartupCoordinator(
        [
            new StubRuntime("same", _ => Task.CompletedTask),
            new StubRuntime("same", _ => Task.CompletedTask)
        ]));
    }

    private sealed class StubRuntime : IIndexRuntime
    {
        private readonly Func<CancellationToken, Task> _initialize;

        public StubRuntime(string indexId, Func<CancellationToken, Task> initialize)
        {
            IndexId = indexId;
            _initialize = initialize;
        }

        public string IndexId { get; }

        public Task InitializeAsync(CancellationToken cancellationToken = default) => _initialize(cancellationToken);

        public IndexStatus GetStatus() => new()
        {
            IndexId = IndexId,
            IndexType = "test",
            IsInitialized = false
        };
    }
}
