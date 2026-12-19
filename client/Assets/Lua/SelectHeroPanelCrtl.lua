local BaseCtrl = require("BaseCrtl")
local LevelCrtl = CS.LevelCrtl.Instance
local DataCenter = CS.DataCenter.Instance
local NetMgr = CS.NetMgr.Instance
local NetTool = CS.NetMsgTool.Instance
local Event = CS.EventCenter.Instance
local EventType = CS.EventType
SelectHeroPanelCrtl = BaseCtrl:New()
SelectHeroPanelCrtl.heroIndex = 0
SelectHeroPanelCrtl.isWons = false
-- 注意：这里不能读 LevelCrtl.SelectHero。
-- 英雄预制体是异步加载的，本文件在 require 阶段执行时它可能还是 null；
-- 而且场景重载后本文件会被重新 require，那时同样没加载完。
-- 所以英雄数量改为每次使用时读取，见下面的 GetHeroCount。

-- 英雄数量：用时再取，避免依赖加载时机
function SelectHeroPanelCrtl:GetHeroCount()
    if LevelCrtl.SelectHero == nil then
        return 0
    end
    return LevelCrtl.SelectHero.Count
end

-- 回去玩家数据，检查是否拥有角色：拥有则不显示价格、按钮改为开始游戏
function SelectHeroPanelCrtl:ChangeInfo()
    -- 英雄数据由服务器下发，响应没回来时 heroDataList 里是 nil，
    -- 此时取 data.id 会直接报 attempt to index a nil value
    local data = DataCenter.heroDataList[self.heroIndex]
    if data == nil then
        return
    end
    local playerData = DataCenter.playerData
    self.isWons = playerData:CheakOwns(data.id)
    if self.isWons then
        self.viewData.txtRoleMoney.text = ""
        self.viewData.txtStartTxt.text = "Go"
    else
        self.viewData.txtRoleMoney.text = data.money
        self.viewData.txtStartTxt.text = "Buy"
    end
    
    self.viewData.txtRoleName.text = data.name
    self.viewData.txtRoleInfo.text = data.info
    self.viewData.txtMoney.text = DataCenter.playerData.money
end


SelectHeroPanelCrtl.UpdateUI = function ()
    SelectHeroPanelCrtl:ChangeInfo()
end
function SelectHeroPanelCrtl:Init()
    -- 先绑定按钮再刷新数据：
    -- 如果反过来，一旦数据未就绪提前 return，按钮就永远绑不上，面板会"卡死"
    self.viewData.btnBack.onClick:AddListener(function ()
        --隐藏选角界面 打开菜单界面
        UIMgr.Mgr:ShowPanel("MenuPanel")
        UIMgr.Mgr:HidePanel("SelectHeroPanel")
    end)
    self.viewData.btnLeft.onClick:AddListener(function ()
        local count = self:GetHeroCount()
        if count == 0 then
            UIMgr:ShowTip("hero resource loading")
            return
        end
        --切换模型
        SelectHeroPanelCrtl.heroIndex = SelectHeroPanelCrtl.heroIndex - 1
        if SelectHeroPanelCrtl.heroIndex < 0 then
            SelectHeroPanelCrtl.heroIndex = count - 1
        end
        LevelCrtl:ChangeHero(SelectHeroPanelCrtl.heroIndex)
        --更新面板数据
        SelectHeroPanelCrtl:ChangeInfo()
    end)
    self.viewData.btnRight.onClick:AddListener(function ()
        local count = self:GetHeroCount()
        if count == 0 then
            UIMgr:ShowTip("hero resource loading")
            return
        end
        SelectHeroPanelCrtl.heroIndex = SelectHeroPanelCrtl.heroIndex + 1
        if SelectHeroPanelCrtl.heroIndex >= count then
            SelectHeroPanelCrtl.heroIndex = 0
        end
        LevelCrtl:ChangeHero(SelectHeroPanelCrtl.heroIndex)
         --更新面板数据
        SelectHeroPanelCrtl:ChangeInfo()
    end)

    self.viewData.btnStart.onClick:AddListener(function ()
        --开始或者购买角色
        if SelectHeroPanelCrtl.isWons then
            --进入游戏
            UIMgr.Mgr:HidePanel("SelectHeroPanel")
            UIMgr.Mgr:ShowPanel("BattlePanel")
            --触发角色初始化事件
            Event:EventTrigger(EventType.PlayerRoleInit)
            Event:EventTrigger(EventType.StartCreateMonster)
        else
             --判断金币够不够如果不够不能买如果够就向服务器发消息
            local playerData = DataCenter.playerData
            if (playerData.money - DataCenter.heroDataList[SelectHeroPanelCrtl.heroIndex].money) >= 0 then
                local byte = NetTool:MakeChangePlayerMoneyMsg(playerData.account,
                playerData.money - DataCenter.heroDataList[SelectHeroPanelCrtl.heroIndex].money
                ,playerData.money)
                if byte~= nil then
                    NetMgr:SendMsg(byte)
                end
                --改变金币
                byte = NetTool:MakeGetPlayerMoneyMsg(DataCenter.playerData.account)
                if byte ~= nil then
                    NetMgr:SendMsg(byte)
                end
                --为玩家添加角色
                byte = NetTool:MakeAddHeroMsg(playerData.account,SelectHeroPanelCrtl.heroIndex + 1)
                if byte ~= nil then
                    NetMgr:SendMsg(byte)
                end
            else
            end
            SelectHeroPanelCrtl:ChangeInfo()
        end
    end)

    -- 绑定完成后刷新一次数据（未就绪时 ChangeInfo 内部会直接返回）
    SelectHeroPanelCrtl:ChangeInfo()
end

function SelectHeroPanelCrtl:OnShow()
    -- 英雄预制体没加载完就不切模型，C# 侧 ChangeHero 会打印警告跳过，
    -- 而不是让面板在打开瞬间就报错
    if self:GetHeroCount() > 0 then
        LevelCrtl:ChangeHero(SelectHeroPanelCrtl.heroIndex)
    end
    Event:RegisterEvent(EventType.UpdateSelectUI,SelectHeroPanelCrtl.UpdateUI)
end

function SelectHeroPanelCrtl:OnHide()
    LevelCrtl:DeletHero()
    Event:UnRegisterEvent(EventType.UpdateSelectUI,SelectHeroPanelCrtl.UpdateUI)
end

function SelectHeroPanelCrtl:OnClose()
    -- 这里清掉运行时状态、并清空 require 缓存，
    -- 下次打开面板会重新执行本文件，heroIndex 会回到文件开头的 0，
    -- 所以不能像以前那样只置 nil 而不清缓存，否则下次拿到的是全 nil 状态
    self.isWons = nil
    self.heroIndex = nil
    self.viewData.btnBack.onClick:RemoveAllListeners()
    self.viewData.btnLeft.onClick:RemoveAllListeners()
    self.viewData.btnRight.onClick:RemoveAllListeners()
    self.viewData.btnStart.onClick:RemoveAllListeners()
    package.loaded["SelectHeroPanelCrtl"] = nil
    _G["SelectHeroPanelCrtl"] = nil
end