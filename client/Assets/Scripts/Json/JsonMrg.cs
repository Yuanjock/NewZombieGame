using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// 使用哪一种方进行Json的读写和解析
/// </summary>
public enum JsonType 
{
    JsonUtlity,
    LitJson,
}

/// <summary>
/// Json管理类，负责Json的读写和解析
/// </summary>
public class JsonMrg
{ 
    private static JsonMrg _instance = new JsonMrg();
    public static JsonMrg Instance => _instance;

    private JsonMrg() { }

    /// <summary>
    /// json数据存储方法，根据传入的JsonType参数选择不同的Json解析方式进行数据的写入
    /// </summary>
    /// <param name="data">要存储的对象</param>
    /// <param name="FileName">存储的文件名</param>
    /// <param name="type">使用哪一个方式</param>
    public void SaveData(System.Object data, string FileName, JsonType type = JsonType.LitJson)
    {
        //存储路径
        string path = Application.persistentDataPath + "/" + FileName + ".json";
        //根据JsonType的值，选择不同的Json解析方式进行数据的写入
        switch (type)
        {
            case JsonType.JsonUtlity:
                File.WriteAllText(path, JsonUtility.ToJson(data));
                break;
            case JsonType.LitJson:
                File.WriteAllText(path, LitJson.JsonMapper.ToJson(data));
                break;
        }
    }


    /// <summary>
    /// 读取json数据的方法，根据传入的JsonType参数选择不同的Json解析方式进行数据的读取和解析
    /// </summary>
    /// <typeparam name="T">对象类型</typeparam>
    /// <param name="FileName">读取的文件名</param>
    /// <param name="type">使用哪一种方案</param>
    /// <returns></returns>
    public T LoadData<T>(string FileName,JsonType type = JsonType.LitJson) where T : new()
    {
        //读取路径
        string path = Application.streamingAssetsPath + "/" + FileName + ".json";
        //如果在StreamingAssets目录下没有找到文件，则尝试在持久化数据路径下寻找
        if (!File.Exists(path))
            path = Application.persistentDataPath + "/" + FileName + ".json";
        //如果在持久化数据路径下也没有找到文件，则返回默认值
        if (!File.Exists(path))
            return new T();
        T data = default;
        switch (type)
        {
            case JsonType.JsonUtlity:
                data = JsonUtility.FromJson<T>(File.ReadAllText(path));
                break;
            case JsonType.LitJson:
                data = LitJson.JsonMapper.ToObject<T>(File.ReadAllText(path));
                break;
        }
        return data;
    }
}
