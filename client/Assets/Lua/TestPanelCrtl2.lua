local BaseCtrl = require("BaseCrtl")

TestPanelCrtl2 = BaseCtrl:New()

function TestPanelCrtl2:Init()
    self.viewData.btnTest.onClick:AddListener(function ()
        _G["UIMgr"].Mgr:ShowPanel("TestPanel")
        _G["UIMgr"].Mgr:HidePanel("TestPanel2")
    end)
end


function TestPanelCrtl2:OnClose()
     self.viewData.btnTest.onClick:RemoveAllListeners()
     self.viewData = nil
     package.loaded["TestPanelCrtl2"] = nil
     _G["TestPanelCrtl2"] = nil
end
