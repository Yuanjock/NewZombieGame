local BaseCtrl = require("BaseCrtl")
local DataCenter = CS.DataCenter.Instance
SettingPanelCrtl = BaseCtrl:New()

function SettingPanelCrtl:Init()
    --监听组件初始化数据
    self.viewData.sliderMusic.value = DataCenter.soundData.MusicValue
    self.viewData.sliderSound.value = DataCenter.soundData.SoundValue
    self.viewData.togMusic.isOn = DataCenter.soundData.MusicMute
    self.viewData.togSound.isOn = DataCenter.soundData.SoundMute
    self.viewData.sliderMusic.onValueChanged:AddListener(function (value)
        DataCenter:ChangeMusicValue(value)
    end)
    self.viewData.sliderSound.onValueChanged:AddListener(function (value)
        DataCenter:ChangeSoundValue(value)
    end)

    self.viewData.togMusic.onValueChanged:AddListener(function (value)
        DataCenter:ChangeMusicMute(value)
    end)

    self.viewData.togSound.onValueChanged:AddListener(function (value)
        DataCenter:ChangeSoundMute(value)
    end)

    self.viewData.btnClose.onClick:AddListener(function ()
        _G["UIMgr"].Mgr:HidePanel("SettingPanel")
    end)
end


function SettingPanelCrtl:OnClose()
    self.viewData.sliderMusic.onValueChanged:RemoveAllListeners()
    self.viewData.sliderSound.onValueChanged:RemoveAllListeners()
    self.viewData.togMusic.onValueChanged:RemoveAllListeners()
    self.viewData.togSound.onValueChanged:RemoveAllListeners()
    self.viewData.btnClose.onClick:RemoveAllListeners()
    self.viewData = nil
    package.loaded["SettingPanelCrtl"] = nil
    _G["SettingPanelCrtl"] = nil
end