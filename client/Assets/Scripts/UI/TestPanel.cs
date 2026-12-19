using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestPanel : BasePanel
{
   public Button btnTest;
   public TextMeshProUGUI txtTest;

    public override void BindItem()
    {
        viewData.Set("btnTest",btnTest);
        viewData.Set("txtTest",txtTest);
        
    }

    public override string GetCrtlName()
    {
        return "TestPanelCrtl";
    }
}
