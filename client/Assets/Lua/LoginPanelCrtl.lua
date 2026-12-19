local baseCrtl = require("BaseCrtl")
local NetMgr = CS.NetMgr.Instance
local NetTool = CS.NetMsgTool.Instance
local Event = CS.EventCenter.Instance
local EventType = CS.EventType
local SceneMgr = CS.UnityEngine.SceneManagement.SceneManager
local DataCenter = CS.DataCenter.Instance
LoginPanelCrtl = baseCrtl:New();
LoginPanelCrtl.isClick = false

local chaekAccount = function()
    local username = LoginPanelCrtl.viewData.inputUsername.text
    local password = LoginPanelCrtl.viewData.inputPassword.text
    if #password < 6 then
        UIMgr:ShowTip("password'length < 6")
        LoginPanelCrtl.viewData.inputPassword.text = ""
        return
    end
    local byte = NetTool:MakeCheakAccountMsg(username,password)
    if byte~=nil then
         NetMgr:SendMsg(byte)
    end
    LoginPanelCrtl.isClick = true
end

LoginPanelCrtl.respone = function (code)
    if code == 200 then
        _G["UIMgr"].Mgr:ClearAll(function ()
            DataCenter.playerData.account = LoginPanelCrtl.viewData.inputUsername.text
            DataCenter.playerData.password = LoginPanelCrtl.viewData.inputPassword.text
            _G["UIMgr"]:ShowTip("Updata after code 200")
            _G["UIMgr"].Mgr:ShowPanel("MenuPanel")
            SceneMgr.LoadScene("StartScene")
            UIMgr.islogin = true
        end)
    else
        _G["UIMgr"]:ShowTip("account or password error")
    end
    LoginPanelCrtl.isClick = false
end
function LoginPanelCrtl:Init()
   
    self.viewData.btnLogin.onClick:AddListener(function ()
        if NetMgr.isConnect then
            if self.isClick== false then
                chaekAccount()
            end
        else
            _G["UIMgr"]:ShowTip("Not Connent Net")
        end
    end)
    self.viewData.btnRegister.onClick:AddListener(function ()
        _G["UIMgr"].Mgr:ShowPanel("RegisterPanel")
        _G["UIMgr"].Mgr:HidePanel("LoginPanel")
    end)
   self.viewData.btnQuit.onClick:AddListener(function ()
        CS.UnityEngine.Application.Quit();
   end)
end

function LoginPanelCrtl:OnShow()
    Event:RegisterEventIntLua(EventType.CheakAccountResponseMsg,self.respone)
end

function LoginPanelCrtl:OnHide()
    
    Event:UnRegisterEventIntLua(EventType.CheakAccountResponseMsg,self.respone)
end
function LoginPanelCrtl:OnClose()
    Event:UnRegisterEventIntLua(EventType.CheakAccountResponseMsg,self.respone)
    self.viewData.btnLogin.onClick:RemoveAllListeners()
    self.viewData.btnRegister.onClick:RemoveAllListeners()
    self.viewData.btnQuit.onClick:RemoveAllListeners()
    self.viewData = nil
    package.loaded["LoginPanelCrtl"] = nil
    _G["LoginPanelCrtl"] = nil
end