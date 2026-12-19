using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuPanel : BasePanel
{
    public Button btnStart;
    public Button btnSetting;
    public Button btnQuit;


    public override void BindItem()
    {
       viewData.Set("btnStart",btnStart);
       viewData.Set("btnSetting",btnSetting);
       viewData.Set("btnQuit",btnQuit);
    }

    public override string GetCrtlName()
    {
        return "MenuPanelCrtl";
    }
}
