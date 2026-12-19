using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RegisterPanel : BasePanel
{
    public TMP_InputField inputUserName;
    public TMP_InputField inputPassWord;
    public TMP_InputField inputRePassWord;

    public Button btnCommit;
    public Button btnBack;
    public override void BindItem()
    {
        viewData.Set("inputUserName",inputUserName);
        viewData.Set("inputPassWord",inputPassWord);
        viewData.Set("inputRePassWord",inputRePassWord);
        viewData.Set("btnCommit",btnCommit);
        viewData.Set("btnBack",btnBack);
    }

    public override string GetCrtlName()
    {
       return "RegisterPanelCrtl";
    }
}
