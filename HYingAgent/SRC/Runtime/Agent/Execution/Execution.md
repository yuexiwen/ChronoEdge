# Execution

## 功能与定位

负责选择和执行任务内部的控制流，以不同策略推进模型调用、工具动作和结果处理。

Console 任务由 Host 按启动配置选择 [DirectExecutor](./DirectExecutor.cs) 或 [ReactExecutor](./ReactExecutor.cs)。

## 当前最小实现

构造注入 IContextBuilder、ILanguageModelRuntime 与 ILogger，ExecuteAsync 接受
BuildContextRequest（系统指令、候选消息和记忆、模型参数及字符上限）：

```text
创建 ExecutionId 日志 Scope
  → ContextBuilder.BuildAsync：按统一预算构造 ModelInvocation
  → 检查取消，调用可选 waitingForModel 回调，再检查取消
  → Model.InvokeAsync（仅一次）
  → 校验并解释 ModelResponse
  → 返回 ExecutionOutcome
```

取消信号传入模型调用，并在调用前后检查取消，避免依赖忽略取消时仍返回成功。
保留文本、FinishReason、Usage 与 ProviderFinishReason；调用方依据 Conclusion 处理，不再解析模型结束原因。
完成规则见[执行结果协议](../../../Contracts/Agent/Execution/Execution.md)：仅 Stop、有效文本且无工具请求时正常交付；
截断、未知、拒绝、过滤和不支持的动作分别表达，非法响应明确报错，不依据正文猜测拒绝或等待用户。
执行结论不是 Task 状态，Delivered 不证明答案正确，也不自动完成业务 Task。
已知调用异常在执行边界记录并重新抛出，主动取消与超时分别记录，无重试或成功形回退。
调用 ContextBuilder，但不实现其预算和组装算法；不读取记忆、不保存历史、不执行工具、不直接修改 Task 状态。
上下文构造失败或取消时不通知 WaitingForModel、不调用模型，异常原样传播；
执行边界记录构造及模型调用失败，编排器不重复记录。
Direct 不执行工具；独立对话仍使用上述路径。

## Configuring task execution

Set `Agent:Execution:Mode` to `Direct` (default) or `ReAct`. Restart after changing
configuration. In ReAct mode, `Agent:Execution:AllowedTools` lists exact local tool
names; an empty list grants no tools. Unknown modes and unregistered names are
configuration errors. The model cannot select a strategy or grant permission.

ReAct accepts a final text response immediately or a single native tool call.
After a successful authorized invocation, the next model request includes the
assistant call and its matching observation, but offers no more tools. Both
requests and the tool share a two-minute cooperative deadline. A batch, second
call, timeout, or failed tool stops execution without automatic retries. Only
the user turn and final assistant output are recorded in conversation history.
MCP tools, Skills, and writes are outside HY1.

## 设计边界

编排器负责公共准备与收尾，执行器拥有包括第一轮 Context 构造调用在内的完整策略。
当前 DirectExecutor 使用 Context 和 Model 能力，初始历史和记忆由编排器获取；
不直接拼装 Provider 请求或读写数据库。ReAct 在初始快照上追加本次调用及结果，交给 Builder 重新预算。
ReAct 必须约束迭代次数、工具调用数、超时与取消；带副作用工具不能因超时就盲目重试。
