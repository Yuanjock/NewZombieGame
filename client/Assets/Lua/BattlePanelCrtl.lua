local baseCrtl = require("BaseCrtl")
local LevelCrtl = CS.LevelCrtl.Instance
local Vector2 = CS.UnityEngine.Vector2
local Event = CS.EventCenter.Instance
local EventType = CS.EventType
BattlePanelCrtl = baseCrtl:New()

BattlePanelCrtl.TowerHP = 0

--先拿到tower的数据然后更新塔的血量
BattlePanelCrtl.UpdateMonsterWaves = function (waves)
    BattlePanelCrtl.viewData.txtWavesInfo.text = waves
end

BattlePanelCrtl.UpdateTowerHp = function (nowHp)
    BattlePanelCrtl.InitTowerHp(nowHp,BattlePanelCrtl.TowerHP)
end

BattlePanelCrtl.InitTowerHp = function (nowHp,MaxHp)
    local TW = Vector2(773 * (nowHp/MaxHp),51)
    BattlePanelCrtl.viewData.towerW.sizeDelta = TW
    BattlePanelCrtl.viewData.txtTowerInfo.text = nowHp
end
function BattlePanelCrtl:Init()
    local towerhp = LevelCrtl.towerHP
    self.TowerHP = towerhp
    self.viewData.txtWavesInfo.text = 0
    self.InitTowerHp(towerhp,self.TowerHP)
end

function BattlePanelCrtl:OnShow()
    Event:RegisterEventIntLua(EventType.UpdateBattleUIHP,self.UpdateTowerHp)
    Event:RegisterEventIntLua(EventType.UpdateBattleUIWaves,self.UpdateMonsterWaves)
end

function BattlePanelCrtl:OnHide()
    Event:UnRegisterEventIntLua(EventType.UpdateBattleUIHP,self.UpdateTowerHp)
    Event:UnRegisterEventIntLua(EventType.UpdateBattleUIWaves,self.UpdateMonsterWaves)
end

function BattlePanelCrtl:OnClose()
    self.viewData = nil
    package.loaded["BattlePanelCrtl"] = nil
    _G["BattlePanelCrtl"] = nil
end