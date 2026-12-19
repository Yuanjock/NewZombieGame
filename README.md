# NewZombieGame

Unity 僵尸塔防 / 第三人称射击 Demo 的**代码仓库**。

## 目录

- `client/` — Unity 2022.3 客户端代码（C# + XLua + Addressables + Socket）
- `server/` — .NET 5 服务器（账号、角色、金币、TCP + protobuf）

## 说明

本仓库只提交**代码、配置和场景**，不包含 `Assets/ArtRes`、`AudioPre`、`UIPre`、`RolePreAndAnimation`、`ABPackge` 等美术、音频、UI 预制体资源。

如需在 Unity 中完整运行，请把本仓库的 `client/` 覆盖到本地完整工程，或从原始资源包补齐资源。

## 文档

- 客户端说明：[client/README.md](client/README.md)
- 服务端说明：[server/README.md](server/README.md)

## 快速开始

1. 启动服务器：

   ```bash
   cd server
   dotnet run
   ```

   默认监听 `127.0.0.1:8080`；账号数据默认写入 `E:\zzlt\data.txt`（可在 `AccountManager.cs` 中修改）。

2. 用 Unity 2022.3 打开 `client/`，从 `Assets/Scenes/GameStart.unity` 启动。
3. 注册 → 登录 → 主菜单 → 选角 → 战斗。

> 请从 `GameStart.unity` 启动，确保 `SceneFSM`、XLua、Addressables 完成初始化。

## 功能概览

- 账号注册 / 登录 / 角色拥有 / 金币同步（TCP + protobuf）
- XLua 热更 UI：C# 面板绑定组件，Lua 控制器处理交互
- Addressables 资源加载与引用计数
- 第三人称射击 + 僵尸波次塔防：NavMesh 寻路、射线命中、塔血量、胜负结算
- 结算金币奖励与服务器写入