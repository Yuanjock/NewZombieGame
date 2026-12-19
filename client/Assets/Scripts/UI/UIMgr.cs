
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

using XLua;
[LuaCallCSharp]
public class UIMgr
{
    private static UIMgr _instance = new UIMgr();
    public static UIMgr Instance => _instance;
    public bool NotFristUse = false;
    private bool IsClear = false;
    private UIMgr()
    {
         
    }

    public void Log()
    {
         Debug.Log("UIMgr");
    }

    public void Init(Transform canvas,Transform worldcanvas)
    {
       _canvas = canvas;
       worldCanvas = worldcanvas;
    }
    private Transform _canvas;
    public Transform worldCanvas;
    private Dictionary<string,Transform> dic = new Dictionary<string, Transform>();
    public void ShowPanel(string name)
    {
        if(IsClear)return;
        //Debug.Log( "开始加载面板: " + name);
        if(dic.ContainsKey(name))
        {
            BasePanel panel = dic[name].GetComponent<BasePanel>();
            panel.OnShowPanel();
            return;
        }

        ABLoader.Instance.AsyncLoadAssets<GameObject>(name, (hander) =>
        {
            if(hander.Result != null)
            {
                GameObject obj = GameObject.Instantiate(hander.Result);
                obj.transform.SetParent(_canvas,false);
                dic.Add(name,obj.transform);
            }
            ABLoader.Instance.Release<GameObject>(name);
        });
    }
    //直接删除对应ui
    public void HidePanel(string name)
    {
        if(IsClear)return;
        if(dic.ContainsKey(name))
        {
            BasePanel panel = dic[name].GetComponent<BasePanel>();
            panel.OnHitPanel();
        }
        
    }

    public void ClearAll(Action callback = null)
    {
        IsClear = true;
        foreach(var item in dic.Values)
        {
            GameObject.Destroy(item.gameObject);
        }
        dic.Clear();
        IsClear = false;
        callback?.Invoke();    
    }
}
