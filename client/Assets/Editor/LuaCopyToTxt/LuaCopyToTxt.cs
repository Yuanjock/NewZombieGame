using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class LuaCopyToTxt : Editor
{
    [MenuItem("XLua/CopyLuaToText")]
    public static void CopyLuaToTxt()
    {
        //Lua锟侥硷拷锟斤拷路锟斤拷
        string path = Application.dataPath + "/Lua/";
        if(!Directory.Exists(path))
        {
            Debug.LogWarning("锟揭诧拷锟斤拷锟侥硷拷锟斤拷");
            return;
        }
        //锟斤拷取Lua锟侥硷拷锟斤拷锟铰碉拷锟斤拷锟斤拷锟侥硷拷锟斤拷锟斤拷
        string[] luaFileName = Directory.GetFiles(path,"*.lua");
        List<string> fileName = new List<string>();
        string namePath;
        string newPath = Application.dataPath + "/ABPackge/LuaTxt";
        //锟斤拷锟斤拷募锟斤拷胁锟斤拷锟斤拷锟斤拷虼唇锟�
        if (!Directory.Exists(newPath))
            Directory.CreateDirectory(newPath);
        else
        {
            //锟斤拷锟斤拷募锟斤拷写锟斤拷锟斤拷锟缴撅拷锟斤拷募锟斤拷锟斤拷碌锟斤拷锟斤拷锟斤拷募锟�
            string[] oldFileName = Directory.GetFiles(newPath);
            foreach (string oldFile in oldFileName)
            {
                File.Delete(oldFile);
            }
        }
        foreach (string luaFile in luaFileName)
        {
            namePath = newPath + luaFile.Substring(luaFile.LastIndexOf("/")) + ".txt";
            fileName.Add(namePath);
            //Debug.Log("锟斤拷锟斤拷锟侥硷拷"+luaFile+"锟斤拷"+namePath);
            File.Copy(luaFile, namePath);
        }
        AssetDatabase.Refresh();
        //锟斤拷text锟侥硷拷锟斤拷锟斤拷为lua锟斤拷AssetBundle
        foreach (string file in fileName)
        {
            string assetPath = file.Substring(file.LastIndexOf("Assets"));
            AssetImporter assetImporter = AssetImporter.GetAtPath(assetPath);
            assetImporter.assetBundleName = "lua";
        }
    }
}
