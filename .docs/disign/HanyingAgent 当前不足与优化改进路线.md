# HanyingAgent 当前不足与优化改进路线

## 1. 目的与基线

本文整理当前实现的不足、影响、优化步骤和验收标准，作为后续按阶段实施的路线。
本文不是功能完成记录，不表示所列方案已经实现，也不安排固定工期。

- 分析日期：2026-12-03。
- 代码基线：`05d43a6`。
- 当前定位：面向学习的 .NET 10 本地 Agent Runtime，单进程、单应用项目的模块化单体。
- 已形成的闭环：后台任务管理、多会话纯文本对话、历史选择、显式工作记忆与上下文预算。
- 尚未形成的闭环：模型提出结构化工具调用、运行时执行、结果回传模型并继续完成任务。

**总体判断：当前主要问题不是缺少模块，而是已有能力尚未贯通，以及长期运行所需的资源与恢复治理尚未建立。**
下面的“不足”多数是现有 MVP 的明确边界，不等同于已经确认的代码缺陷。
本文不是专项漏洞审计，也不据此宣称当前实现适合远程多用户部署。

## 2. 当前不足清单

优先级按本地学习项目的演进收益划分：P1 优先完成能力闭环，P2 完善使用体验与长期运行能力，
P3 在明确需求后推进。若要开放远程或多用户访问，身份授权与数据隔离必须提升为上线前置条件。

| 编号 | 不足与代码事实 | 影响 | 优先级 |
|---|---|---|---|
| G1 | 缺少工具型执行策略：当前只有纯文本 DirectExecutor，尚未实现 ReactExecutor；共享模型与 Context 能力也尚不支持工具协议。Direct 不执行工具是预期边界，不是其职责缺陷。 | Runtime 尚不能通过独立的工具型执行器，自主调用已有工具完成任务。 | P1 |
| G2 | 工具入口已有任务归属校验，但 AllowedTools 仅过滤发现结果；HasSideEffects 只是元数据，尚无任务级执行授权策略。 | 扩展工具循环前，需要建立不可被模型参数绕过的允许列表与副作用控制。 | P1，工具接入前完成 |
| G3 | MCP 独立于 IToolManager，入口返回 SDK 类型，尚无 ToolObservation 映射。 | 本地与外部工具没有统一业务入口，执行器若直接调用 MCP 将重复实现控制逻辑。 | P1，工具闭环后接入 |
| G4 | Skill、Prompt 只提供发现、加载或渲染；尚未接入需要这些能力的执行策略及其 Context 路径。 | 模块存在，但无法改变当前任务处理能力；不要求 DirectExecutor 接入这些能力。 | P2 |
| G5 | 用户、会话、任务、历史、记忆均使用进程内存；无任务重启恢复。 | 退出后丢失数据，不能提供可靠的长期助手体验。 | P2，长期使用前完成 |
| G6 | 同会话互斥，但没有全局任务并发上限、有界等待队列或统一保留策略。 | 多会话提交可持续增加在途任务；历史、结果、记忆及调用 ID 随使用累积。 | P2，长期运行前完成 |
| G7 | Token 计数采用 UTF-8 字节数加协议余量，默认模型窗口为 4096；当前预算只覆盖纯文本消息。 | 估算保守，中文及 JSON 记忆可能较早占满预算；工具定义与结果还不能直接加入现有预算逻辑。 | 工具预算 P1，精确计数 P2 |
| G8 | 模型调用非流式；Console 使用 ReadLine，不做完整输入行重绘。 | 生成期间没有增量回答，后台通知与输入提示的交互体验有限。 | P2 |
| G9 | 单项目靠约定维护层次；编排器依赖具体执行器和会话管理器，任务管理器使用 DI 工厂。 | 当前开发简单，但替换执行策略、独立测试和后续远程适配存在额外耦合。 | 按需调整，不单独大重构 |
| G10 | 无根目录 README、global.json 或 GitHub Actions 配置；主说明夹杂历史验收记录。 | 新贡献者发现入口较慢，SDK 选择和持续回归缺少仓库级自动约束，文档容易过期。 | P1，低成本基础工作 |
| G11 | 当前是可信本地用户上下文，没有远程登录、租户隔离或跨进程任务协调。 | 不能直接包装 HTTP 接口后宣称支持生产多用户服务。 | P3；远程部署前必须完成 |

### 2.1 主要实现依据

以下链接用于回溯当前结论；实现变化后应同步更新本文，不把这张清单当成永久事实。

- G1、G7：[LocalContextBuilder](../../HanyingAgent/SRC/Runtime/Agent/Context/LocalContextBuilder.cs)、
  [OllamaLanguageModelRuntime](../../HanyingAgent/SRC/Infrastructure/LanguageModels/OllamaLanguageModelRuntime.cs)、
  [DirectExecutor](../../HanyingAgent/SRC/Runtime/Agent/Execution/DirectExecutor.cs)。
- G2：[LocalToolManager](../../HanyingAgent/SRC/Runtime/Agent/Capabilities/Tools/LocalToolManager.cs)、
  [Tools 当前约束](../../HanyingAgent/SRC/Runtime/Agent/Capabilities/Tools/Tools.md)。
- G3：[MCP 当前边界](../../HanyingAgent/SRC/Infrastructure/Mcp/Mcp.md)、
  [McpToolClient](../../HanyingAgent/SRC/Infrastructure/Mcp/McpToolClient.cs)。
- G4：[Skills](../../HanyingAgent/SRC/Runtime/Agent/Capabilities/Skills/Skills.md)、
  [Prompts](../../HanyingAgent/SRC/Runtime/Agent/Capabilities/Prompts/Prompts.md)。
- G5、G6：[InMemoryAgentState](../../HanyingAgent/SRC/Infrastructure/Persistence/InMemoryAgentState.cs)、
  [InMemoryWorkingMemoryStore](../../HanyingAgent/SRC/Infrastructure/Persistence/InMemoryWorkingMemoryStore.cs)、
  [LocalTaskManager](../../HanyingAgent/SRC/Runtime/Management/Tasks/LocalTaskManager.cs)。
- G7：[ConservativeModelTokenCounter](../../HanyingAgent/SRC/Infrastructure/LanguageModels/ConservativeModelTokenCounter.cs)。
- G8、G9：[ConsoleApplication](../../HanyingAgent/SRC/Host/Console/ConsoleApplication.cs)、
  [DialogueOrchestrator](../../HanyingAgent/SRC/Runtime/Agent/Orchestration/DialogueOrchestrator.cs)、
  [ApplicationHost](../../HanyingAgent/SRC/Host/ApplicationHost.cs)。
- G11：[项目说明中的本地身份与运行限制](../../HanyingAgent/HanyingAgent.md)。

## 3. 改进原则与依赖

1. DirectExecutor 始终保持最简单的纯文本直接问答，不执行工具，不加载 Skill、渲染 Prompt 或调用 MCP；
   新增独立的 ReactExecutor 承担工具循环，并显式选择，不给 Direct 添加复杂模式开关。
2. 先贯通一个只读工具，不同时加入自动 Skill 选择、多工具并行、规划器和任务恢复。
3. 业务 TaskStatus 仍是唯一任务状态来源；工具循环内部步骤不另建一套竞争的任务状态机。
4. 超时或取消不证明外部副作用已撤销；不因结果未知而自动重试。
5. 优先完善单进程模块化单体；没有独立部署需求时，不拆微服务。
6. 每个阶段独立验收；后续计划不以牺牲当前取消、历史保存、归属检查和终态保护语义为代价。

### 3.1 执行策略的职责边界

这里的 ReactExecutor 指 ReAct 执行策略，不是前端 React 框架；该组件尚未实现。
已有历史和工作记忆仍按当前公共编排流程准备，本次边界调整不要求移除这些能力。

| 组件 | 职责与限制 |
|---|---|
| DirectExecutor | 调用 Context Builder 和一次模型，解释并返回结果；不扩展为工具循环，不因模型提出工具请求而自动切换策略。 |
| ReactExecutor | 管理有界的模型、工具与 Observation 循环；后续按需要使用 Skill、Prompt，但不以这些模块为首版前置条件。 |
| 公共编排与策略选择 | 准备输入、历史和记忆，依据可信配置或任务选项选择执行器，并协调结果保存；不承担 ReAct 循环。 |
| Context Builder | 按所选策略提供纯文本或工具消息的组装与预算能力，不替执行器选择下一步动作，也不自行调用工具。 |
| 模型适配器 | 映射 Provider 的文本或工具协议，不执行工具；支持工具协议不意味着所有执行器都必须使用工具。 |
| ToolManager 与 MCP 适配器 | 提供受控工具发现与调用；MCP 作为工具来源适配，不由 DirectExecutor 或 ReactExecutor 直接管理连接。 |
| Skill / Prompt Manager | 提供内容发现、加载或渲染，由需要的策略显式使用；不自动改变 Direct 的输入和行为。 |

```text
公共编排 → 显式选择执行策略
           ├─ DirectExecutor → Context → Model（一次）→ 结果
           └─ ReactExecutor → Context → Model
                               ↑         │
                               └─ Observation ← ToolManager
                                                  ├─ 本地工具
                                                  └─ MCP 适配器
```

共享的是能力契约和必要的协议处理，不是让 ReactExecutor 继承 DirectExecutor，
也不是给 DirectExecutor 加上工具、Skill、Prompt 或 MCP 的可选执行分支。

### 3.2 阶段依赖

```text
A 工程基线
├─ B 最小本地工具闭环 → C MCP 统一适配
│                    └→ D Skill / Prompt 显式接入
├─ E1 全局容量与保留策略
└─ E2 本地持久化

B → F1 流式响应
实际预算利用率需求 → F2 Tokenizer 优化
明确远程部署需求 → F3 身份授权与服务化准备
```

E1、E2 不依赖 MCP 或 Skill 完成，可以独立推进。
若需要“重启后保持工具调用记录”，则持久化设计需要同时对齐 B 的调用记录语义。
F1、F2、F3 互不构成顺序依赖。

## 4. 阶段 A：建立可重复的工程基线

**目标：让后续行为变化有稳定入口、环境和回归约束。对应 G10。**

实施步骤：

1. 增加根目录 README，只保留项目定位、当前能力、环境准备、运行与测试命令及文档入口。
2. 选择并验证团队支持的 .NET SDK，通过 global.json 固定 SDK 选择与 rollForward 策略；
   TargetFramework 与 SDK 版本是不同概念，不因本机安装较新 SDK 就自动升级目标框架。
3. 增加 GitHub Actions，先采用与当前 Windows 文件系统测试相符的运行环境，
   执行依赖还原和 Release 测试，并将构建警告作为错误。
4. 将当前功能说明与历史验收记录分开：主说明只表达现状，历史结果保留在 workmile，
   不把某次测试总数当成永久的当前结果。

可沿用的本地命令，从仓库根执行：

```powershell
dotnet restore '.\HanyingAgent\HanyingAgent.slnx'
dotnet test '.\HanyingAgent\TEST\HanyingAgent.Tests\HanyingAgent.Tests.csproj' --no-restore --configuration Release --nologo --verbosity minimal -warnaserror
```

验收标准：干净检出后可按 README 运行；CI 不依赖本机 Ollama 或私有 MCP Server；
真实模型联调单独记录，不与离线测试混为一谈。

## 5. 阶段 B：通过 ReactExecutor 打通受控的本地工具闭环

**目标：新增独立的 ReactExecutor，使用现有 get_current_time 完成“模型请求工具 → 执行 → 回传 → 最终回答”，不扩展 DirectExecutor 的职责。对应 G1、G2 及 G7 的工具预算部分。**

### B1. 固定执行策略与权限边界

1. 在公共编排与执行器之间增加最小执行策略契约，由 Host 组合选择机制；
   依据可信配置或任务选项，在开始执行前选择 DirectExecutor 或 ReactExecutor。
   两者作为独立实现，不通过继承 Direct 或增加其模式分支复用控制流。
2. Direct 保持默认且继续拒绝工具动作；ReactExecutor 的允许工具、最大模型调用次数、最大工具调用次数、
   任务总期限和工具结果预算由可信配置确定，并在启动时校验。
3. 在任务接受时绑定有效工具策略；工具发现和实际调用都校验该策略。
   不能将 ListToolDefinitionsRequest.AllowedTools 当成授权凭证。
4. 第一版只开放无副作用的时间工具；HasSideEffects 不是授权机制，
   副作用工具在具备明确批准与审计机制之前不进入可执行集合。

验收标准：模型即使提出已注册但未获准的工具名，也不能执行；Direct 的行为不变；
循环配置非法时启动失败，而不是运行时退化为无限调用。

### B2. 补齐模型协议与上下文

1. 为 ReactExecutor 的请求补齐模型适配器的工具协议能力，映射工具 Schema、结构化调用参数和返回消息；
   Direct 继续发送无工具定义的纯文本请求，不把普通回答文本解析成命令。
   执行前仍须按具体工具约束校验参数，合法 JSON 对象不等于符合 Schema。
2. 保留稳定的调用关联 ID；模型未提供 ID 时由适配层分配，并保证工具结果能对应原调用。
3. 扩展 Context 的工具模式，将工具定义、assistant 调用、tool 结果及协议开销全部计入预算。
   现有纯文本路径继续保持原有校验规则。
4. 工具调用与结果作为完整协议片段处理，不留下孤立结果或未配对调用；
   当前问题和继续执行所必需的工具片段放不下时明确失败。
5. 第一版只支持单次模型响应中的一个工具调用；遇到多个调用或不支持的内容类型，
   在执行前明确拒绝，避免先执行一部分后再报“不支持”。

验收标准：覆盖正确调用、错误 JSON、未知工具、调用 ID 对应、工具预算超限及多调用拒绝；
无工具请求仍能走原纯文本路径；不静默丢弃结构化字段或伪装成完整回答。

### B3. 实现有界循环与状态流转

1. 在独立的 ReactExecutor 中实现循环：构建请求 → 调用模型 → 校验动作 → 调用 IToolManager →
   回传 Observation → 再次调用模型；收到有效最终回答时结束。
2. 为 ITaskStore 补齐受保护的循环状态流转，例如
   `Running → WaitingForModel → WaitingForTool → Running`；
   取消和终态不能被下一轮回调覆盖。
3. 每次模型调用和工具调用前检查任务取消、总期限和次数上限；
   命中上限返回明确失败原因，不将中间文本标记为成功。
   期限触发时请求协作式取消，本地执行停止并收尾前不提前释放会话；
   远端副作用无法确认时保留“结果未知”，不声称动作已经撤销。
4. 区分工具业务失败、协议失败和结果未知；第一版采用保守策略，
   工具未成功时结束任务，不自动重试，不自动重新调用整个对话。
5. 保存工具调用及结果关联信息；最终回答保存成功后才报告任务完成。
   后续历史选择只接纳格式完整且符合成功政策的记录。

验收标准：端到端完成一次时间查询；循环上限、工具超时、执行中取消、结果保存失败均可观察；
会话在执行和收尾期间仍被正确占用；已有任务的取消与终态语义不退化。

## 6. 阶段 C：统一 MCP 与本地工具入口

**目标：ReactExecutor 通过工具业务契约使用 MCP 工具，不感知 MCP SDK；DirectExecutor 不接入 MCP。依赖 B，对应 G3。**

实施步骤：

1. 增加 MCP 到工具业务契约的适配器；复用现有连接管理，不重写传输层。
2. 建立工具目录快照，固定一次任务看到的 Schema 与来源；
   定义刷新失败、Server 离线和工具变更的处理政策。
3. 为模型暴露满足其命名约束的唯一工具名，内部保存到 ServerName + ToolName 的明确映射；
   不依赖可能产生碰撞的简单字符串拼接。
4. 将 IsError、文本及可支持的 StructuredContent 映射为统一结果；
   图片、资源和超限结果明确拒绝，或在后续提供 Artifact 后返回引用，不静默丢弃。
5. 复用 B 的任务允许列表、调用 ID、输出预算与取消逻辑；未知副作用属性按保守政策处理，
   MCP Server 的声明不替代宿主授权。
6. 保留“新请求可重连、失败调用不自动重放”的边界。

验收标准：本地与 MCP 工具可以通过同一业务入口调用；
不同 Server 的同名工具不会串路由；断连、超时、IsError 和不支持的结果形态均保持可见。

## 7. 阶段 D：显式接入 Skill 与 Prompt

**目标：在需要这些能力的执行策略（如 ReactExecutor）中先形成可预测的内容使用方式，再考虑模型自动选择；不扩展 DirectExecutor。依赖 B，对应 G4。**

实施步骤：

1. 先支持由用户或可信配置显式选择一个 Skill 或 Prompt，不一次性把全部正文塞入上下文。
2. Prompt 渲染输出作为待组装文本，不自动升级为 System 指令；
   参数经字面值替换后仍保持原有信任级别。
3. 通过受控操作加载 Skill，按预算将正文加入 Context；
   明确内容优先级，不允许 Skill 覆盖宿主策略、扩大工具权限或修改任务限额。
4. 为工具定义、Skill、Prompt、历史和记忆明确预算顺序与省略政策；
   用户显式要求使用的内容放不下时应提示失败，而不是悄悄省略后继续。
5. 显式接入稳定后，再增加只暴露名称与描述的自动选择入口。
   沿用现有启动快照，不同时增加磁盘惰性加载与热更新。

验收标准：可追踪本次使用的内容及来源；未知名称、渲染失败和预算不足均明确反馈；
加载 Skill 不会获得新权限；默认未配置目录时原对话行为不变。

## 8. 阶段 E：补齐长期运行能力

### E1. 全局容量与保留策略

**目标：资源占用有上界。对应 G6，可独立于 B、C、D 推进。**

1. 先增加全局在途任务上限，达到上限明确拒绝；容量检查、任务创建和会话占用保持一致，
   避免拒绝后留下孤立任务或被占用的会话。
2. 需要排队时再引入有界队列，同时定义接受语义、排队取消、等待期限、公平性与退出处理。
3. 为任务结果、对话历史、记忆条数与正文大小分别配置保留或写入上限。
   删除、过期与分页游标失效必须有一致政策，不清理活动任务所需的数据。
4. 工具调用 ID 不能简单按时间淘汰后允许再次执行。
   需先定义任务关闭后的拒绝规则、调用记录保留范围及持久化幂等边界。
5. 记忆容量增长后再增加 Owner 索引与查询下推，避免每轮读取全部候选后过滤排序。

验收标准：超限请求被确定性拒绝，既有任务仍可完成；清理不破坏活动任务、归属检查、
历史配对和重复调用保护；运行日志可观察当前在途量、拒绝及清理数量。

### E2. 本地持久化与重启语义

**目标：重启保留数据，但不盲目恢复可能产生副作用的执行。对应 G5，可独立推进。**

1. 优先采用 SQLite 实现已有 Store 端口，保留内存实现供离线测试使用。
2. 固定本地用户标识，设计数据库版本与迁移；
   仅替换 Store 而每次创建新用户，不能实现可用的历史恢复。
3. 将任务接受与会话占用、终态结果与会话释放分别放在事务内，
   保持当前内存共享锁提供的跨 Store 一致性。
4. 保留任务与消息、调用 ID 和结果的关联；按需要增加数据库约束与状态版本检查。
5. 第一版重启时将未完成任务收敛为明确的中断失败，并释放其会话；
   有未确认工具调用时保留“结果未知”信息，不自动重放。
6. 定义数据库位置、访问权限、备份、显式删除和保留期限；
   数据持久化后不能继续沿用“退出即丢失”的隐私说明。

验收标准：重启后可找到原用户、历史和记忆；模拟保存失败不产生半完成结果；
崩溃遗留任务不永久占用会话，也不自动重复外部动作。

## 9. 阶段 F：按实际需求优化体验与部署

### F1. 流式响应

在 B 的终态与工具协议稳定后，为模型契约增加流式事件；
区分文本增量、完整工具调用、用量和最终结束原因。
工具参数片段未收齐前不得执行；增量输出不代表任务成功，也不直接作为完整历史保存。
Console 保持单一输出协调入口，验证中断、取消及多会话通知不会重复或串接回答。

### F2. Token 估算与上下文利用率

先记录估算值与模型实际用量的偏差，不记录正文，再决定是否引入匹配模型的 tokenizer。
需要覆盖具体 chat template、工具 Schema 与多语言内容；保留安全余量和字符保护上限。
若 tokenizer 不可用，明确采用保守回退或拒绝策略，不静默使用未知模型预算。
是否自动摘要应单独设计，不能用摘要替代原始历史或在失败时静默丢弃信息。

### F3. 多用户与远程部署准备

仅在明确需求后实施：增加真实身份来源，将用户隔离与授权贯穿查询、记忆、工具和结果存储，
并解决配额、审计、秘密管理、跨进程任务协调及恢复。
不能把当前 LocalUserContext 直接当成远程身份来源，也不能把 MCP 子进程当成沙箱。
先在同一进程内收紧必要的契约依赖；独立服务化必须另行设计网络失败、一致性与幂等语义，
不能假设替换 DI 注册就等价于完成分布式改造。

## 10. 实施与验收约束

- 每次实现只选择一个可验收的小阶段；B1、B2、B3 可以分批提交，但 B3 验收前不宣称工具闭环完成。
- 优先在现有测试项目中增加会因本次行为变化而失败的用例，使用可控模型、工具和时钟；
  MCP 继续使用本地测试 Server，不依赖外部服务。
- 常规修改先运行受影响测试；改动任务状态、存储事务或共享模型协议时，再执行全套离线回归。
- 真机联调补充验证模型工具协议与实际响应，不代替确定性的自动化测试；
  记录模型版本、配置和结果，避免将一次联调推广为所有模型兼容。
- 工具策略可停止启用，后续任务重新选择 DirectExecutor，但切换前需停止接受新工具任务并收尾已有任务；
  配置回退不意味着工具副作用可撤销。数据库迁移也需要独立的备份与回退政策。
- 每阶段完成后同步主说明与相关模块文档；仅修改本文不表示对应代码已经落地。

建议首先实施 A，然后以 B 为下一条主线；若已经有长期保存数据或持续运行的实际需求，
可将 E1、E2 提前，不必等待 MCP、Skill 或流式响应全部完成。
