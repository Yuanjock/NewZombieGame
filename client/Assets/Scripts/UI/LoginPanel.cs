using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginPanel : BasePanel
{
    public TMP_InputField inputUsername;
    public TMP_InputField inputPassword;
    public Button btnLogin;
    public Button btnRegister;

    public Button btnQuit;

    public override void BindItem()
    {
        
        viewData.Set("inputUsername",inputUsername);
        viewData.Set("inputPassword",inputPassword);
        viewData.Set("btnLogin",btnLogin);
        viewData.Set("btnRegister",btnRegister);
        viewData.Set("btnQuit",btnQuit);
        
    }

    public override string GetCrtlName()
    {
        return "LoginPanelCrtl";
    }
}
