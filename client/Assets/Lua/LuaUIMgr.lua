local LuaUIMgr ={}
LuaUIMgr.Mgr = CS.UIMgr.Instance
local Event = CS.EventCenter.Instance
local EventType = CS.EventType
--用于存储tip给TipPanel面板使用
LuaUIMgr._panelMsg = {}


function LuaUIMgr:ShowTip(msg)
    self._panelMsg["TipPanel"] = msg
    self.Mgr:ShowPanel("TipPanel")
end


function LuaUIMgr:GetTip(name)
    local v = self._panelMsg[name]
    self._panelMsg[name] = nil
    return v   
end


function LuaUIMgr.InitOverResult(code)

    LuaUIMgr.Mgr:ShowPanel("OverPanel")
    if code == 0 then
        LuaUIMgr._panelMsg["InitOverResult"] = "Success"
        LuaUIMgr._panelMsg["InitOverInfo"] = "Get money 200$"
    else
        LuaUIMgr._panelMsg["InitOverResult"] = "Failure"
        LuaUIMgr._panelMsg["InitOverInfo"] = "Get money 20$"
    end
end

function LuaUIMgr:GetOverAllInfo()
    local result = self._panelMsg["InitOverResult"]
    local info = self._panelMsg["InitOverInfo"]
    return result,info
end

function LuaUIMgr:Init()
    Event:RegisterEventIntLua(EventType.GameOver,self.InitOverResult)
end

function LuaUIMgr:Dispose()
    Event:UnRegisterEventIntLua(EventType.GameOver,self.InitOverResult)
end
LuaUIMgr:Init()
return LuaUIMgr