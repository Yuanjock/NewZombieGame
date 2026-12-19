local baseCrtl = require("BaseCrtl")
local SceneMgr = CS.UnityEngine.SceneManagement.SceneManager
local NetMgr = CS.NetMgr.Instance
local NetTool = CS.NetMsgTool.Instance
local DataCenter = CS.DataCenter.Instance
MenuPanelCrtl = baseCrtl:New()




function MenuPanelCrtl:Init()
     self.viewData.btnStart.onClick:AddListener(function ()
        --进入游戏逻辑
        UIMgr.Mgr:ShowPanel("SelectHeroPanel")
        UIMgr.Mgr:HidePanel("MenuPanel")
     end)
     self.viewData.btnSetting.onClick:AddListener(function ()
        --打开设置面板
         UIMgr.Mgr:ShowPanel("SettingPanel")
     end)
     self.viewData.btnQuit.onClick:AddListener(function ()
        --退出游戏退到登入场景
        _G["UIMgr"].Mgr:ClearAll()
        SceneMgr.LoadScene("BeginScene")
     end)
     local byte = NetTool:MakeGetAllHeroDataMsg(DataCenter.playerData.account)
     if byte ~= nil then
         NetMgr:SendMsg(byte)
     end
     byte = NetTool:MakeGetPlayerMoneyMsg(DataCenter.playerData.account)
      if byte ~= nil then
         NetMgr:SendMsg(byte)
     end

end

function MenuPanelCrtl:OnShow()
end

function MenuPanelCrtl:OnClose()
    self.viewData.btnStart.onClick:RemoveAllListeners()
    self.viewData.btnSetting.onClick:RemoveAllListeners()
    self.viewData.btnQuit.onClick:RemoveAllListeners()
    self.viewData = nil
    package.loaded["MenuPanelCrtl"] = nil
    _G["MenuPanelCrtl"] = nil
end