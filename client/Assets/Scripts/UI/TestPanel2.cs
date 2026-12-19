using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestPanel2 : BasePanel
{
    public Button btnTest;


    public override void BindItem()
    {
        viewData.Set("btnTest",btnTest);
    }

    public override string GetCrtlName()
    {
        return "TestPanelCrtl2";
    }
}
