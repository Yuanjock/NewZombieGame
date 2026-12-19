using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OverPanel : BasePanel
{
    public Button btnClose;
    public TextMeshProUGUI txtResult;
    public TextMeshProUGUI txtInfo;



    public override void BindItem()
    {
       viewData.Set("btnClose",btnClose);
       viewData.Set("txtResult",txtResult);
       viewData.Set("txtInfo",txtInfo);
    }

    public override string GetCrtlName()
    {
        return "OverPanelCrtl";
    }
}
