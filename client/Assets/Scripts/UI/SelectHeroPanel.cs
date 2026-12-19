using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectHeroPanel : BasePanel
{
    public Button btnBack;
    public Button btnLeft;
    public Button btnRight;
    public Button btnStart;
    public TextMeshProUGUI txtStartTxt;

    public TextMeshProUGUI txtMoney;

    public TextMeshProUGUI txtRoleName;
    public TextMeshProUGUI txtRoleInfo;
     public TextMeshProUGUI txtRoleMoney;
    public override void BindItem()
    {
        viewData.Set("btnBack",btnBack);
        viewData.Set("btnLeft",btnLeft);
        viewData.Set("btnRight",btnRight);
        viewData.Set("txtMoney",txtMoney);
        viewData.Set("txtRoleName",txtRoleName);
        viewData.Set("txtRoleInfo",txtRoleInfo);
        viewData.Set("txtRoleMoney",txtRoleMoney);
        viewData.Set("btnStart",btnStart);
        viewData.Set("txtStartTxt",txtStartTxt);
    }

    public override string GetCrtlName()
    {
        return "SelectHeroPanelCrtl";
    }
}
