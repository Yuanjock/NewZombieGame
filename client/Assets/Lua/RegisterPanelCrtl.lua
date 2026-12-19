local baseCrtl = require("BaseCrtl")
local Event = CS.EventCenter.Instance
local EventType = CS.EventType
local NetTool = CS.NetMsgTool.Instance
local NetMgr = CS.NetMgr.Instance
RegisterPanelCrtl = baseCrtl:New();

--注册回调
function RegisterPanelCrtl.respone(code)
    if code == 200 then
        --返回登入界面
        UIMgr.Mgr:ShowPanel("LoginPanel")
        UIMgr.Mgr:HidePanel("RegisterPanel")
    else
        UIMgr:ShowTip("Error code "..code)
    end
end

--验证账号密码是否合理
function RegisterPanelCrtl:CheakAccount()
    local account = self.viewData.inputUserName.text
    local password = self.viewData.inputPassWord.text
    local repassword = self.viewData.inputRePassWord.text
    if #password< 6 then
        UIMgr:ShowTip("password'length < 6")
        return
    elseif password~= repassword then
        UIMgr:ShowTip("password!=repassword")
        self.viewData.inputRePassWord.text = ""
        return
    else
        --发消息
        local byte = NetTool:MakeRegisterAccountMsg(account,password)
        if byte~=nil then
         NetMgr:SendMsg(byte)
        end
        self.viewData.inputUserName.text = ""
        self.viewData.inputPassWord.text = ""
        self.viewData.inputRePassWord.text = ""
    end
end


function RegisterPanelCrtl:Init()
    self.viewData.btnCommit.onClick:AddListener(function()
        --注册账号通过网络发给服务器
        if NetMgr.isConnect then
            self:CheakAccount()
        else
            UIMgr:ShowTip("not connect net")
        end
    end)

    self.viewData.btnBack.onClick:AddListener(function()
        _G["UIMgr"].Mgr:ShowPanel("LoginPanel")
        _G["UIMgr"].Mgr:HidePanel("RegisterPanel")
        end)
end


function RegisterPanelCrtl:OnShow()
    Event:RegisterEventIntLua(EventType.RegisterAccountResponseMsg,self.respone)
end

function RegisterPanelCrtl:OnHide()
    Event:UnRegisterEventIntLua(EventType.RegisterAccountResponseMsg,self.respone)
end

function RegisterPanelCrtl:OnClose()
    Event:UnRegisterEventIntLua(EventType.RegisterAccountResponseMsg,self.respone)
    self.viewData.btnCommit.onClick:RemoveAllListeners();
    self.viewData.btnBack.onClick:RemoveAllListeners();
    self.viewData = nil
    package.loaded["RegisterPanelCrtl"] = nil
    _G["RegisterPanelCrtl"] = nil
end