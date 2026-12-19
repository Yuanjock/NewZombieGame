# NewZoobeServer — 账号 / 角色 / 金币服务端（.NET 5）

`NewZoobeGame` 的配套 TCP 服务器：负责账号注册/登录、角色拥有列表、金币读取与修改，数据持久化到本地 JSON Lines 文件。

战斗本身在客户端本地进行，服务器目前只做**账号与养成数据**的同步。

---

## 1. 技术栈

| 分类 | 技术 |
|---|---|
| 运行时 | .NET 5 Console App |
| 网络 | `System.Net.Sockets`（Socket / BeginAccept / BeginReceive / BeginSend） |
| 序列化 | Google.Protobuf 3.36.2 |
| 存储 | JSON Lines 文本文件（`System.Text.Json`） |
| 并发 | `lock`（连接字典 / 文件读写） + `System.Threading.Timer` |

---

## 2. 工程结构

```
NewZoobeServer/
├─ Program.cs              # 入口：数据迁移、启动 Server、初始化消息工具
├─ Server.cs               # 监听、Accept、在线客户端字典、心跳扫描、广播
├─ Client.cs               # 单连接：收包、粘包/分包、消息分发、回包
├─ AccountManager.cs       # 注册/登录/角色/金币/数据迁移/持久化
├─ UserData.cs             # 账号数据结构
├─ Msg/
│  ├─ NetMsgTool.cs        # 消息 ID ↔ protobuf 类型映射、组包
│  └─ *.cs                 # protobuf 生成的消息类
└─ NewZoobeServer.csproj
```

> 消息类由客户端的 `Proto/Proto/*.proto` 通过 `protoc` 生成后拷贝到 `Msg/`。

---

## 3. 总体架构

```mermaid
flowchart TD
    A[Program.Main] --> B[AccountManager.EnsureDefaultRoles / EnsureDefaultGold]
    B --> C[Server.Start 127.0.0.1:8080]
    C --> D[Socket.BeginAccept]
    A --> E[NetMsgTool.init]
    D --> F[Client 实例<br/>BeginReceive]
    F --> G[dataBuffer 追加]
    G --> H[DealMsg<br/>8 字节包头拆包]
    H --> I{MsgID}
    I -->|10002| J[AccountManager.Login]
    I -->|10004| K[AccountManager.Register]
    I -->|10006| L[AccountManager.GetUserData]
    I -->|10008| M[AccountManager.AddRole]
    I -->|10009| N[GetUserData → Gold]
    I -->|10010| O[AccountManager.UpdateGold 乐观锁]
    I -->|10001| P[刷新 LastHeartTime + 回心跳]
    J/K/L/M/N/O/P --> Q[NetMsgTool.GenerateBytes]
    Q --> R[Client.BeginSend]
    C --> S[心跳 Timer<br/>每秒扫描，10 秒未心跳剔除]
```

### 3.1 分层

| 层 | 类 | 职责 |
|---|---|---|
| 入口 | `Program` | 数据迁移、启动监听、初始化消息工具 |
| 连接管理 | `Server` | Accept、在线字典、心跳超时、广播 |
| 单连接 | `Client` | 收包、粘包/分包、按 MsgID 分发、组包回包 |
| 业务 | `AccountManager` | 注册/登录/角色/金币/迁移/持久化 |
| 数据 | `UserData` | 账号、密码、角色列表、金币 |
| 协议 | `NetMsgTool` | MsgType ↔ ID、protobuf 序列化、8 字节包头 |

---

## 4. 网络协议

### 4.1 包格式

```
+----------------+----------------+----------------------+
| MsgID (4 byte) | Length (4 byte)| Body (protobuf)      |
+----------------+----------------+----------------------+
```

- 整数为 **Little-Endian**（`BinaryPrimitives.WriteInt32LittleEndian`）。
- `Client.DealMsg` 维护 `dataBuffer`，循环读取 8 字节头 + 包体，处理粘包/分包。
- 包体长度没有显式上限校验（Demo 级实现）。

### 4.2 协议表

| MsgID | 消息 | 方向 | 字段 | 说明 |
|---|---|---|---|---|
| `10001` | `HeartMsg` | C→S / S→C | `int64 time` | 心跳，服务器收到后刷新 `LastHeartTime` 并回发 |
| `10002` | `CheakAccountMsg` | C→S | `string account`、`string password` | 登录校验 |
| `10003` | `CheakAccountResponseMsg` | S→C | `int32 code` | 登录结果 |
| `10004` | `RegisterAccountMsg` | C→S | `string account`、`string password` | 注册 |
| `10005` | `RegisterAccountResponseMsg` | S→C | `int32 code` | 注册结果 |
| `10006` | `GetAllHeroDataMsg` | C→S | `string account` | 请求角色列表 |
| `10007` | `GetAllHeroDataResponseMsg` | S→C | `repeated int32 data` | 拥有的角色 id |
| `10008` | `AddHeroMsg` | C→S / S→C | `string account`、`int32 id`、`int32 code` | 添加角色 / 结果 |
| `10009` | `GetPlayerMoneyMsg` | C→S / S→C | `string username`、`int32 money`、`int32 code` | 查询金币 / 结果 |
| `10010` | `ChangePlayerMoneyMsg` | C→S / S→C | `string account`、`int32 newmoney`、`int32 oldmoney`、`int32 code` | 修改金币 / 结果 |

### 4.3 状态码

| code | 含义 |
|---|---|
| `200` | 成功 |
| `401` | 注册失败：账号已存在（或账号/密码为空） |
| `402` | 账号不存在 |
| `403` | 密码错误 |
| `404` | 金币旧值不一致（乐观锁失败） |

---

## 5. 账号与数据

### 5.1 数据结构

```csharp
public class UserData
{
    public int Id { get; set; }
    public string Account { get; set; }
    public string Password { get; set; }
    public List<int> OwnRoleIds { get; set; } = new List<int>();
    public int Gold { get; set; } = 150;
}
```

### 5.2 持久化

- 文件：`AccountManager.DataPath`，当前为 **`E:\zzlt\data.txt`**（硬编码）。
- 格式：**JSON Lines**，每行一个 `UserData` 的 JSON。
- 写入：
  - 注册：`File.AppendAllText` 追加一行；
  - 角色/金币/迁移：`SaveAll` 全量重写。
- 读取：逐行 `JsonSerializer.Deserialize`，损坏行跳过，不影响其他账号。
- 并发：`fileLock` 保护文件读写。

### 5.3 默认数据与迁移

- 新账号默认 `OwnRoleIds = [1]`、`Gold = 150`。
- 启动时执行：
  - `EnsureDefaultRoles()`：为没有角色的老用户补角色 1；
  - `EnsureDefaultGold()`：为缺少 `Gold` 字段的老用户补 150（已花光 `Gold=0` 的用户不会被误重置）。

### 5.4 金币乐观锁

`UpdateGold(account, oldGold, newGold)`：

1. 查找账号；
2. 如果 `data.Gold != oldGold` → 返回 `404`；
3. 否则写入 `newGold` → 返回 `200`。

用于防止两个客户端/两个请求同时改金币时互相覆盖。

---

## 6. 心跳与连接管理

- 客户端每 **2 秒**发送 `HeartMsg`（10001）。
- 服务器 `Server` 用 `System.Threading.Timer`：
  - 每 **1 秒**扫描一次；
  - 距 `LastHeartTime` 超过 **10 秒** → `RemoveClient` 关闭连接。
- `Client.LastHeartTime` 在：
  - 连接建立时初始化；
  - 收到心跳时刷新。
- 连接关闭/异常时从 `Server.dic` 移除并打印在线人数。

---

## 7. 运行方式

### 7.1 环境

- .NET SDK 5.0 或更高。
- Windows（路径 `E:\zzlt\data.txt` 为 Windows 绝对路径）。

### 7.2 启动

```bash
cd server
dotnet run
```

默认监听：`127.0.0.1:8080`，最大连接队列 50。

启动前请确认：

1. `E:\zzlt\` 目录存在且可写（或修改 `AccountManager.DataPath` 为项目内相对路径，例如 `Path.Combine(AppContext.BaseDirectory, "data.txt")`）；
2. 客户端 `NetMgr` 中的服务器地址与端口一致（`127.0.0.1:8080`）。

### 7.3 控制台命令

- `exit`：退出服务器；
- `send`：向所有在线客户端广播一条心跳（Demo 测试用）。

---

## 8. 与客户端的对应关系

| 客户端 | 服务器 |
|---|---|
| `NetMgr.Init()` 连接 `127.0.0.1:8080` | `Server.Start("127.0.0.1", 8080, 50)` |
| `NetMsgTool.MakeXxxMsg` 组包 | `Client.DealMsg` 拆包 |
| `MsgHandlerMgr` 按 ID 分发 | `Client.ReceiveData` 按 ID switch |
| `DataCenter` 缓存账号/角色/金币 | `AccountManager` / `UserData` 持久化 |
| `LoginPanelCrtl` / `SelectHeroPanelCrtl` / `OverPanelCrtl` | `AccountManager` 业务 |

---

## 9. 已知限制

- **密码明文存储**，没有哈希/加盐，仅用于学习 Demo。
- **数据文件路径硬编码** 为 `E:\zzlt\data.txt`，换机器/部署前必须修改。
- **`NetMsgTool` 是单例共享缓冲区/消息对象**：多客户端高并发发送时存在竞争风险；生产环境应改为每连接独立发送缓冲，或加锁/对象池。
- 没有数据库、Token/Session、TLS/加密、限流、防重放。
- 服务器不做战斗逻辑/结果校验，战斗完全在客户端本地。
- 没有断线重连、账号封禁、日志落盘等生产能力。
- `AccountManager` 每次读写都全量加载/重写文件，账号量大时性能有限。

---

## 10. 关键文件

| 功能 | 文件 |
|---|---|
| 入口 | `Program.cs` |
| 监听/心跳/在线管理 | `Server.cs` |
| 单连接收发包 | `Client.cs` |
| 账号/角色/金币业务 | `AccountManager.cs` |
| 账号数据结构 | `UserData.cs` |
| 消息 ID/组包 | `Msg/NetMsgTool.cs` |
| protobuf 消息类 | `Msg/*.cs` |