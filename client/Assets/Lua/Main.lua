-- Lua 热更层入口
-- 由 LuaMain.cs 执行 require("Main") 加载本文件
-- 注意:CtrlMgr 不加 local,它必须成为全局变量,C# 的 CtrlMgrCSharp 才能按名字取到
UIMgr = require("LuaUIMgr")