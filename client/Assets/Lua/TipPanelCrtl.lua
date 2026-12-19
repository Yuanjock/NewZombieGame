local baseCrtl = require("BaseCrtl")

TipPanelCrtl = baseCrtl:New();


function  TipPanelCrtl:Init()
    self.viewData.btnClose.onClick:AddListener(function ()
        _G["UIMgr"].Mgr:HidePanel("TipPanel")
    end)
end


function TipPanelCrtl:OnShow()
    self.viewData.txtInfo.text = _G["UIMgr"]:GetTip("TipPanel")
end

function TipPanelCrtl:OnHide()
end


function TipPanelCrtl:OnClose()
    self.viewData.btnClose.onClick:RemoveAllListeners()
    self.viewData = nil
    package.loaded["TipPanelCrtl"] = nil
    _G["TipPanelCrtl"] = nil
end