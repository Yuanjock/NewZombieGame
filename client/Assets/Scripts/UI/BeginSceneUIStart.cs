using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeginSceneUIStart : MonoBehaviour
{
    void Start()
    {
        UIMgr.Instance.ShowPanel("LoginPanel");
    }
}
