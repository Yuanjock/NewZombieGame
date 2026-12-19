using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Slider sliderMusic;
    public Slider sliderSound;

    public Toggle togMusic;
    public Toggle togSound;

    public Button btnClose;

    public override void BindItem()
    {
        viewData.Set("sliderMusic",sliderMusic);
        viewData.Set("sliderSound",sliderSound);
        viewData.Set("togMusic",togMusic);
        viewData.Set("togSound",togSound);
        viewData.Set("btnClose",btnClose);
      
        
    }

    public override string GetCrtlName()
    {
        return "SettingPanelCrtl";
    }
}
