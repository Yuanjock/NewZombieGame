using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using XLua;
 [CSharpCallLua]
public static class LuaConfig
{
    [CSharpCallLua]
    public static List<Type> types = new List<Type>()
    {
        typeof(Action<int>),
        typeof(Action),
        typeof(UnityAction<float>),
        typeof(UnityAction<bool>)
    };
}


public class LuaMgr : SingletonManager<LuaMgr>
{
    //lua解析器
    private LuaEnv env;

    //lua脚本
    private Dictionary<string,TextAsset> txtLua = new Dictionary<string, TextAsset>();
    //获取_G表
   public LuaTable Global
    {
        get
        {
            return env.Global;
        }       
    }
    private LuaMgr(){}
    //初始化函数
    public void Init()
    {
        if(env != null)
            return;
        env  = new LuaEnv();
        //文件重定向
        //env.AddLoader(CustomLoaderFile);
        //AB文件重定向
        env.AddLoader(CustomABLoaderFile);
    }

    public LuaTable GetTable()
    {
        return env.NewTable();
    }
    //执行lua脚本
    public void DoLuaFile(string filename)
    {
        string file = string.Format("require('{0}')",filename);
        env.DoString(file);
    }

    //GC
    public void Tick()
    {
        if(env == null)
        {
            Debug.Log("解析器未初始化"); 
            return;          
        }  
        env.Tick();     
    }

    public void InitLuaFile(List<TextAsset> files)
    {
        for(int i = 0;i<files.Count;i++)
        {
            //Debug.Log(files[i].name);
            txtLua.Add(files[i].name,files[i]);
        }
    }


    //销毁解析器
    public void Dispose()
    {
        if(env == null)
        {
            Debug.Log("解析器未初始化"); 
            return;          
        }
        env.Dispose();
    }
    //直接读取lua文件
    private byte[] CustomLoaderFile(ref string filename)
    {
        // Lua 模块名中的点对应目录分隔符,例如 require("Core.CtrlMgr") -> Lua/Core/CtrlMgr.lua
        string relativePath = filename;
        string path = Application.dataPath+"/Lua/"+relativePath+".lua";
        if(File.Exists(path))
        {
            return File.ReadAllBytes(path);
        }
        Debug.Log("CustomLoaderFile重定向失败   file:"+filename);
        return null;
    }
    /// <summary>
    /// 后面打包时稍作修改必须先加载lua脚本成功后在进行在进行回调初始化lua
    /// </summary>
    /// <param name="filename"></param>
    /// <returns></returns>
    private byte[] CustomABLoaderFile(ref string filename)
    {
        string newname = filename+".lua";
        if(txtLua.ContainsKey(newname))
            return txtLua[newname].bytes;
        Debug.Log("CustomABLoaderFile重定向失败   file:"+filename);
        return null;
    }
}
