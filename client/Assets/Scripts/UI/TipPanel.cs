using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{

    public TextMeshProUGUI txtInfo;
    public Button btnClose;
    public override void BindItem()
    {
        this.gameObject.transform.SetAsFirstSibling();
        viewData.Set("txtInfo",txtInfo);
        viewData.Set("btnClose",btnClose);
    }

    public override string GetCrtlName()
    {
        return "TipPanelCrtl";
    }
}
