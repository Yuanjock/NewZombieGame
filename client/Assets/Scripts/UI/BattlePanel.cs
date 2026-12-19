using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BattlePanel : BasePanel
{
    public TextMeshProUGUI txtTowerInfo;
    public TextMeshProUGUI txtWavesInfo;

    public RectTransform towerW;

    public override void BindItem()
    {
        viewData.Set("txtTowerInfo",txtTowerInfo);
        viewData.Set("txtWavesInfo",txtWavesInfo);
        viewData.Set("towerW",towerW);
    }

    public override string GetCrtlName()
    {
        return "BattlePanelCrtl";
    }
}
