local BaseCtrl = require("BaseCrtl")

TestPanelCrtl = BaseCtrl:New()
function TestPanelCrtl:Init()
    self.viewData.txtTest.text = "123"
    self.viewData.btnTest.onClick:AddListener(function ()
        print("onClick")
        _G["UIMgr"].Mgr:ShowPanel("TestPanel2")
        _G["UIMgr"].Mgr:HidePanel("TestPanel")
    end)
end


function TestPanelCrtl:OnClose()
    self.viewData.btnTest.onClick:RemoveAllListeners()
    self.viewData = nil
    package.loaded["TestPanelCrtl"] = nil
    _G["TestPanelCrtl"] = nil
end
