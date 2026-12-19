# NewZoobeGame — 僵尸塔防 / 第三人称射击 Demo（Unity 客户端）

一个 Unity 2022.3 的 3D 僵尸波次塔防 + 第三人称射击 Demo。

客户端包含完整的 **登录/注册 → 主菜单 → 选角/购买 → 战斗 → 结算** 流程；账号、角色拥有、金币通过 TCP + protobuf 与 `NewZoobeServer` 同步。UI 逻辑使用 XLua 编写，资源使用 Addressables 管理。

---

## 1. 技术栈

| 分类 | 技术 |
|---|---|
| 引擎 | Unity 2022.3.62f3c1 |
| 语言 | C#、Lua（XLua） |
| UI | UGUI、TextMeshPro |
| 资源 | Addressables（ABLoader 封装） |
| 寻路 | Unity NavMesh / NavMeshAgent |
| 网络 | `System.Net.Sockets`、`SocketAsyncEventArgs` |
| 序列化 | Google.Protobuf |
| 动画 | Animator（角色/僵尸/射击） |

---

## 2. 工程结构

```
NewZoobeGame/
├─ Assets/
│  ├─ Scenes/
│  │  ├─ GameStart.unity        # 启动场景（GameBegin + SceneFSM）
│  │  ├─ BeginScene.unity       # 登录/注册
│  │  └─ StartScene.unity       # 主菜单/选角/战斗
│  ├─ Scripts/
│  │  ├─ GameBegin/             # 启动入口，DontDestroyOnLoad
│  │  ├─ SceneFSM/              # 启动流程状态机
│  │  ├─ NetMode/               # NetMgr、NetMsgTool、MsgHandlerMgr、消息类
│  │  ├─ UI/                    # BasePanel + 各 C# 面板
│  │  ├─ DataCenter/            # PlayerData、HeroData、SoundData
│  │  ├─ EventCenter/           # C#/Lua 共用事件中心
│  │  ├─ LevelCrtl/             # 战斗总控（塔血量/胜负/角色生成）
│  │  ├─ PlayerCrtl/            # 第三人称玩家控制/射击
│  │  ├─ ZombieCrtl/            # 僵尸 AI/攻击/死亡
│  │  ├─ Object/                # MonsterPos 刷怪、Tower、特效销毁
│  │  ├─ CameraMove/            # 第三人称相机
│  │  ├─ AssetMgr/              # ABLoader（Addressables 引用计数）
│  │  ├─ Audio/                 # 音乐/音效控制
│  │  ├─ LuaMgr/                # XLua 解析器/加载器
│  │  └─ Json/                  # 本地 JSON 读写
│  ├─ Lua/                      # Lua 控制器（UI 逻辑）
│  ├─ ABPackge/                 # Lua 文本资源（Addressables 用）
│  ├─ AddressableAssetsData/    # Addressables 分组配置
│  ├─ StreamingAssets/          # HeroData.json
│  ├─ ArtRes/                   # 第三方美术资源
│  └─ XLua/                     # XLua 插件
├─ Proto/
│  ├─ Proto/                    # .proto 源文件
│  ├─ Csharp/                   # protoc 生成结果
│  └─ protoc.exe
└─ ProjectSettings/
```

> 本仓库只提交代码、配置和场景；`Assets/ArtRes`、`AudioPre`、`UIPre`、`RolePreAndAnimation`、`ABPackge` 等美术/音频/预制体资源未提交，克隆后需从本地完整工程补齐。

---

## 3. 总体架构

```mermaid
flowchart TD
    A[GameStart.unity<br/>GameBegin DontDestroyOnLoad] --> B[SceneFSM]
    B --> C[GameStartState<br/>NetMgr / NetMsgTool / LuaMgr / DataCenter 初始化]
    C --> D[LoadingAssetsState<br/>Addressables 加载 Lua / Canvas / Audio]
    D --> E[EnterBeginSceneState<br/>加载 BeginScene + 执行 Main.lua]
    E --> F[BeginScene<br/>LoginPanel / RegisterPanel]
    F --> G[StartScene<br/>MenuPanel → SelectHeroPanel → BattlePanel → OverPanel]

    G --> H[LevelCrtl<br/>玩家 / 僵尸波次 / 塔血量 / 胜负]
    G --> I[UIMgr + BasePanel + Lua Controller]
    G --> J[NetMgr<br/>SocketAsyncEventArgs]
    J --> K[NewZoobeServer<br/>账号 / 角色 / 金币]
```

### 3.1 分层

| 层 | 主要类 | 职责 |
|---|---|---|
| 启动/流程 | `GameBegin`、`SceneFSM`、`BaseSceneState` | 初始化模块、加载资源、切场景 |
| UI | `BasePanel`、各 `XxxPanel`、`UIMgr`、Lua `XxxPanelCrtl` | 面板展示、按钮事件、UI 状态 |
| 数据 | `DataCenter`、`PlayerData`、`HeroData`、`SoundData` | 玩家/英雄/音频配置 |
| 事件 | `EventCenter`、`EventType` | C# 与 Lua 之间的事件解耦 |
| 网络 | `NetMgr`、`NetMsgTool`、`MsgHandlerMgr`、Handler | 连接、收发、粘包、protobuf、消息分发 |
| 玩法 | `LevelCrtl`、`PlayerCrtl`、`ZombieCrtl`、`MonsterPos`、`Tower`、`CameraMove` | 射击、刷怪、寻路、塔防、胜负 |
| 资源 | `ABLoader`、Addressables Groups | 异步加载、引用计数、释放 |

### 3.2 启动流程

1. `GameStart.unity` 中的 `GameBegin` 调用 `SceneFSM.Init()`，并 `DontDestroyOnLoad`。
2. `GameStartState`：
   - `NetMgr.Init()`：创建 Socket、设置 `127.0.0.1:8080`、注册收发回调；
   - `NetMsgTool.init()`：初始化 protobuf 消息字典；
   - `LuaMgr.Init()`：创建 XLua `LuaEnv`；
   - `DataCenter.Init()`：加载 `SoundData`、`HeroData`。
3. `LoadingAssetsState`：通过 Addressables 加载 Lua 文本、`Canvas`、`WorldCanvas`、`MusicAudio`、`SoundAudio`。
4. `EnterBeginSceneState`：加载 `BeginScene`，执行 `Main.lua`。
5. `BeginScene`：登录/注册。
6. 登录成功后 Lua 侧加载 `StartScene`，进入主菜单 → 选角 → 战斗 → 结算。

> 运行时请从 `GameStart.unity` 启动，不要直接从 `BeginScene` 或 `StartScene` Play，否则 FSM、Lua、Addressables 尚未初始化。

---

## 4. Lua + C# UI 架构

### 4.1 面板绑定

`BasePanel` 是 C# 面板基类：

```csharp
void Awake()
{
    viewData = LuaMgr.Instance.GetTable();     // 传给 Lua 的组件表
    BindItem();                                // 子类绑定 Button/Text 等
    string name = GetCrtlName();               // 例如 "LoginPanelCrtl"
    LuaMgr.Instance.DoLuaFile(name);
    crtl = LuaMgr.Instance.Global.Get<IUI>(name);
    crtl.SetView(viewData);                    // 组件交给 Lua
    crtl.OnShow();                             // Lua 初始化/注册事件
}
```

- C# 面板只负责**暴露组件**（`viewData.Set("btnLogin", btnLogin)`）。
- Lua 控制器实现 `IUI` 接口：`SetView / OnShow / OnHide / OnClose`。
- 按钮点击、文本刷新、面板切换都在 Lua 中完成，便于热更。

### 4.2 UIMgr

`UIMgr` 负责：

- `ShowPanel(name)`：通过 `ABLoader` 异步加载 UI 预制体，实例化到 `Canvas`，并缓存；
- `HidePanel(name)`：调用 `BasePanel.OnHitPanel()`；
- `ClearAll()`：清空面板，用于切场景/退出登录。

### 4.3 事件中心

`EventCenter` 同时暴露给 C# 和 Lua：

```csharp
EventCenter.Instance.RegisterEvent<int>(EventType.CheakAccountResponseMsg, OnLoginResponse);
EventCenter.Instance.EventTrigger<int>(EventType.GameOver, 0);
```

Lua 侧通过 `Event:RegisterEventIntLua(...)` / `Event:EventTrigger(...)` 使用。网络响应、战斗 UI 更新、结算等都用事件解耦。

---

## 5. 网络系统

### 5.1 包格式

```
+----------------+----------------+----------------------+
| MsgID (4 byte) | Length (4 byte)| Body (protobuf)      |
+----------------+----------------+----------------------+
```

- 整数为 **Little-Endian**。
- 客户端 `NetMgr` 维护 `cache` 分包缓存，处理粘包/分包。
- 接收数据先进入 `receiveQueue`，在 `Update` 主线程消费，避免在 IO 回调里操作 Unity API。
- 发送数据进入 `sendQueue`，`Update` 中合并成一个大包（上限 2048 字节）后 `SendAsync`。

### 5.2 协议表

| MsgID | 消息 | 方向 | 字段 |
|---|---|---|---|
| `10001` | `HeartMsg` | 双向 | `int64 time` |
| `10002` | `CheakAccountMsg` | C→S | `string account`、`string password` |
| `10003` | `CheakAccountResponseMsg` | S→C | `int32 code` |
| `10004` | `RegisterAccountMsg` | C→S | `string account`、`string password` |
| `10005` | `RegisterAccountResponseMsg` | S→C | `int32 code` |
| `10006` | `GetAllHeroDataMsg` | C→S | `string account` |
| `10007` | `GetAllHeroDataResponseMsg` | S→C | `repeated int32 data` |
| `10008` | `AddHeroMsg` | C→S / S→C | `string account`、`int32 id`、`int32 code` |
| `10009` | `GetPlayerMoneyMsg` | C→S / S→C | `string username`、`int32 money`、`int32 code` |
| `10010` | `ChangePlayerMoneyMsg` | C→S / S→C | `string account`、`int32 newmoney`、`int32 oldmoney`、`int32 code` |

状态码：

| code | 含义 |
|---|---|
| `200` | 成功 |
| `401` | 注册失败：账号已存在 |
| `402` | 账号不存在 |
| `403` | 密码错误 |
| `404` | 金币旧值不一致（乐观锁） |

### 5.3 客户端收发链路

```
NetMgr.Init()
  ├─ Socket.ConnectAsync
  ├─ SocketAsyncEventArgs.Receive → cache.AddRange → DealMsg()（拆包）
  │    └─ receiveQueue.Enqueue(packet)
  ├─ Update() → 主线程消费 receiveQueue → MsgHandlerMgr.Find(id, data)
  │    └─ XxxMsgHandler → EventCenter.EventTrigger(...)
  │         └─ Lua UI / DataCenter
  ├─ Update() → 合并 sendQueue → Socket.SendAsync
  └─ InvokeRepeating("SendBaseMsg", 2s)：心跳
```

心跳与超时：

- 客户端每 **2 秒**发送 `HeartMsg`；
- 客户端超过 **10 秒**未收到服务器心跳 → 关闭连接、清空 UI、重载 `BeginScene`；
- 服务器超过 **10 秒**未收到客户端心跳 → 踢下线（服务端 1 秒扫描一次）。

### 5.4 与服务器的数据同步

| 时机 | 客户端行为 |
|---|---|
| 登录 | 发送 `CheakAccountMsg`，收到 `200` 后加载 `StartScene` |
| 注册 | 发送 `RegisterAccountMsg`，收到 `200` 后回到登录页 |
| 进入菜单 | 请求角色列表与金币（`GetAllHeroDataMsg` / `GetPlayerMoneyMsg`） |
| 选角 | 已拥有角色直接开始；未拥有则扣金币 + 添加角色（`ChangePlayerMoneyMsg` / `AddHeroMsg`） |
| 结算 | 根据胜负给金币奖励（成功 +200，失败 +20），通过 `ChangePlayerMoneyMsg` 写回服务器 |

---

## 6. 战斗玩法

### 6.1 流程

1. `SelectHeroPanel` 点击开始：
   - 隐藏选角面板，显示 `BattlePanel`；
   - 触发 `PlayerRoleInit`（在出生点生成玩家角色、绑定 `PlayerCrtl`、相机跟随）；
   - 触发 `StartCreateMonster`（刷怪点开始按波次生成僵尸）。
2. `MonsterPos` 协程：
   - 每波生成 `monsterNum` 个僵尸，间隔 `offectTime`；
   - 波与波之间间隔 `WavesOffectTime`；
   - 总怪物数 = `monsterNum * Waves`。
3. `ZombieCrtl`：
   - `NavMeshAgent` 寻路到塔；
   - 距离塔 5 米内按 `offect` 间隔攻击，`AtkEvent` 用 `OverlapSphere` 检测 `Tower` 层；
   - 死亡后 `DeathEvent` 通知 `LevelCrtl.RemoveMonster()`。
4. `PlayerCrtl`：
   - WASD 驱动 Animator 的 `Hspeed`/`Vspeed`；
   - 鼠标 X 轴旋转角色；
   - 左键触发 `Fire`，动画事件 `ShootEvent` 用 `Physics.RaycastAll` 打 `Monster` 层，造成伤害。
5. 胜负：
   - 所有僵尸死亡 → `GameOver(0)` → 胜利；
   - 塔血量 ≤ 0 → `GameOver(1)` → 失败；
   - `OverPanel` 显示结果并发放金币奖励。

### 6.2 相机

`CameraMove` 跟随玩家，鼠标滚轮控制距离（`MinDic`~`MaxDic`），位置和旋转分别用 `Lerp`/`Slerp` 平滑。

---

## 7. 资源与配置

### 7.1 Addressables 分组

| 分组 | 内容 |
|---|---|
| `Lua` | Lua 脚本（`*.lua.txt`） |
| `UIPanel` | 登录/注册/菜单/选角/战斗/结算等 UI 预制体 |
| `HeroPre` | 英雄模型预制体（按 `HeroPre` 标签加载） |
| `Zombie` | 僵尸预制体 `Z1` |
| `Effect` | 射击特效 `FireEffect` |
| `AudioClip` / `AudioPre` | 背景音乐、音效、音频源预制体 |
| `Built In Data` | Editor Scene List / Resources |

`ABLoader` 对 Addressables 句柄做缓存和引用计数，`Release` 时按计数释放。

### 7.2 配置

- `Assets/StreamingAssets/HeroData.json`：英雄配置（id / name / pre / info / money）。
- `SoundData.json`：音乐/音效音量与静音，由 `JsonMrg` 读写本地文件。
- 服务器返回的账号、角色拥有、金币由 `DataCenter` 缓存。

---

## 8. 运行方式

### 8.1 启动服务器

先启动 `NewZoobeServer`（默认 `127.0.0.1:8080`），详见 `../server/README.md`。

### 8.2 启动客户端

1. 用 Unity **2022.3.62f3c1** 打开 `client/`。
2. 打开 `Assets/Scenes/GameStart.unity`。
3. 点击 Play。
4. 在登录页注册账号，再登录；进入菜单后选角、开始战斗。

> Addressables 相关：如果运行时提示资源加载失败，检查 `AddressableAssetsData` 分组是否完整，以及 Play Mode Script 是否使用 Asset Database / 已构建的 Bundles。

---

## 9. 已知限制

- 战斗是**单机玩法**，服务器只同步账号、角色、金币，不做战斗校验/帧同步。
- 账号密码明文存储，仅用于 Demo，不可用于生产。
- **仓库只提交代码/配置/场景**，不包含 `Assets/ArtRes`、`AudioPre`、`UIPre`、`RolePreAndAnimation`、`ABPackge` 等美术、音频、UI 预制体资源；本地完整 Unity 工程仍保留全部资源，克隆仓库后需从原始工程补齐资源才能在 Unity 中运行。
- 网络层没有自动重连；心跳超时会重载 `BeginScene`。
- 没有对象池、断线重连、战斗回放、移动端/WebGL 适配。
- 部分第三方美术/音效资源版权归原作者所有，公开仓库前请确认授权。

---

## 10. 关键文件

| 功能 | 文件 |
|---|---|
| 启动入口 | `Assets/Scripts/GameBegin/GameBegin.cs` |
| 启动状态机 | `Assets/Scripts/SceneFSM/SceneFSM.cs`、`FSMState/*` |
| Lua 管理器 | `Assets/Scripts/LuaMgr/LuaMgr.cs` |
| UI 基类 | `Assets/Scripts/UI/Base/BasePanel.cs` |
| UI 管理器 | `Assets/Scripts/UI/UIMgr.cs` |
| 网络管理 | `Assets/Scripts/NetMode/NetMgr.cs` |
| 消息编解码 | `Assets/Scripts/NetMode/NetMsgTool.cs` |
| 消息分发 | `Assets/Scripts/NetMode/MsgHandlerMgr.cs`、`MsgHandler/*` |
| 数据中心 | `Assets/Scripts/DataCenter/DataCenter.cs` |
| 事件中心 | `Assets/Scripts/EventCenter/EventCenter.cs` |
| 战斗总控 | `Assets/Scripts/LevelCrtl/LevelCrtl.cs` |
| 玩家控制 | `Assets/Scripts/PlayerCrtl/PlayerCrtl.cs` |
| 僵尸 AI | `Assets/Scripts/ZombieCrtl/ZombieCrtl.cs` |
| 刷怪 | `Assets/Scripts/Object/MonsterPos.cs` |
| 资源加载 | `Assets/Scripts/AssetMgr/ABLoader.cs` |
| Lua UI | `Assets/Lua/*.lua` |