using HYingAgent.Contracts.Management.Users.Models;
using HYingAgent.Contracts.Management.Users.Operations;
using HYingAgent.Contracts.Management.Users.Operations.Requests;

namespace HYingAgent.Runtime.Management.Users;

public sealed class LocalUserContext(IUserManager users)
{
    private readonly SemaphoreSlim _initialization = new(1, 1);
    private UserInfo? _user;

    public async Task<UserId> GetUserIdAsync(CancellationToken cancellationToken)
    {
        await _initialization.WaitAsync(cancellationToken);
        try
        {
            _user ??= await users.CreateAsync(new CreateUserRequest("Local user"), cancellationToken);
            return _user.Id;
        }
        finally
        {
            _initialization.Release();
        }
    }
}
