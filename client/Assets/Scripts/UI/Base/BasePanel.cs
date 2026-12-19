using UnityEngine;
using XLua;

[CSharpCallLua]
public interface IUI
{
    void SetView(LuaTable table);
    void OnShow();
    void OnHide();
    void OnClose();

}

public abstract class BasePanel:MonoBehaviour
{
    //组件lua表
    protected LuaTable viewData;
    //lua表映射
    protected IUI crtl;

    void Awake()
    {
        viewData = LuaMgr.Instance.GetTable();
         //子类实现组件的绑定
        BindItem();
        //获取对应的lua脚本名
        string name = GetCrtlName();
        //加载对应的lua脚本
        LuaMgr.Instance.DoLuaFile(name);
        //获取table的对应映射
        crtl = LuaMgr.Instance.Global.Get<IUI>(name);
        //将对应的组件传给lua
        crtl.SetView(viewData);
        //调用对应的lua实现
        crtl.OnShow();
    }

    public abstract void BindItem();
    public abstract string GetCrtlName();
    public void OnShowPanel()
    {
        crtl?.OnShow();
        gameObject.SetActive(true);
    }
    public void OnHitPanel()
    {
        crtl?.OnHide();
        gameObject.SetActive(false);
    }
    void OnDestroy()
    {
        viewData?.Dispose();
        crtl?.OnClose();
        viewData = null;
        crtl = null;
    }

}