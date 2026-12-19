local baseCrtl = require("BaseCrtl")
local SceneMgr = CS.UnityEngine.SceneManagement.SceneManager
local DataCenter = CS.DataCenter.Instance
local NetMgr = CS.NetMgr.Instance
local NetTool = CS.NetMsgTool.Instance
local DataCenter = CS.DataCenter.Instance
OverPanelCrtl = baseCrtl:New();
OverPanelCrtl.isSuccess = false

function OverPanelCrtl:Init()
    local result,info = UIMgr:GetOverAllInfo()
    self.viewData.txtResult.text = result
    self.viewData.txtInfo.text = info
    if  result == 'Success' then
        self.isSuccess = true
    else
        self.isSuccess = false
    end
    self.viewData.btnClose.onClick:AddListener(function ()
        -- 先清空所有面板，再重载当前战斗场景：
        -- 重载会销毁旧场景里的 LevelCrtl / 刷怪点 / 怪物 / 玩家，
        -- 新场景的 LevelCrtl 会在 Start 里重新加载资源并重新注册事件，
        -- 相当于把整局战斗的状态全部复位（不必手写 Reset 去逐个还原字段）。
        -- 注意：ClearAll 用的是 GameObject.Destroy，帧末才真正销毁，
        -- 所以这里的回调执行期间不会重入；
        -- 而 Canvas 是 DontDestroyOnLoad 的，面板不会随场景销毁，
        -- 因此 ShowPanel 在同一帧调用也是安全的。
        UIMgr.Mgr:ClearAll(function ()
            SceneMgr.LoadScene(SceneMgr:GetActiveScene().name);
            UIMgr.Mgr:ShowPanel("MenuPanel")
            local num = 0
            if OverPanelCrtl.isSuccess then
                num = 200
            else
                num = 20
            end
            local playerData = DataCenter.playerData
            local byte = NetTool:MakeChangePlayerMoneyMsg(playerData.account,
                playerData.money + num
                ,playerData.money)
            if byte~= nil then
                NetMgr:SendMsg(byte)
            end
        end) 
    end)
end


function OverPanelCrtl:OnClose()
    self.viewData.btnClose.onClick:RemoveAllListeners();
    self.viewData = nil
     package.loaded["OverPanelCrtl"] = nil
    _G["OverPanelCrtl"] = nil
end