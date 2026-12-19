using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
public class LoadingAssetsState:BaseSceneState
{
    private int Count;
    public override void EnterState()
    {
       
        UnityEngine.Debug.Log("LoadingAssetsState");
        UnityEngine.Debug.Log("异步加载资源");
        //主要是加载所有的Lua脚本
        List<string> filename = new List<string>(){"Lua"};
        ABLoader.Instance.LoadAssetsAsync<TextAsset>(filename, (result) =>
        {
            if(result.Count != 0)
            {
                LuaMgr.Instance.InitLuaFile(new List<TextAsset>(result));
                Count++;
            }

        }, UnityEngine.AddressableAssets.Addressables.MergeMode.Union);



        ABLoader.Instance.AsyncLoadAssets<GameObject>("Canvas", (handler) =>
        {
            if(handler.Result != null)
            {
                GameObject obj = GameObject.Instantiate(handler.Result);
                SceneFSM.Instance.canvas = obj.transform;
                GameObject.DontDestroyOnLoad(obj);
                Count++;
            }

        });

        ABLoader.Instance.AsyncLoadAssets<GameObject>("WorldCanvas", (handler) =>
        {
            if(handler.Result != null)
            {
                GameObject obj = GameObject.Instantiate(handler.Result);
                SceneFSM.Instance.worldcanvas = obj.transform;
                GameObject.DontDestroyOnLoad(obj);
                Count++;
            }
        });

        ABLoader.Instance.AsyncLoadAssets<GameObject>("MusicAudio", (handler) =>
        {
            if(handler.Result!= null)
            {
                GameObject obj = GameObject.Instantiate(handler.Result);
                AudioCrtl.Instance.SetAudio(obj.GetComponent<AudioSource>());
                GameObject.DontDestroyOnLoad(obj);
                Count++;
            }
        });
        ABLoader.Instance.AsyncLoadAssets<GameObject>("SoundAudio", (handler) =>
        {
            if(handler.Result!= null)
            {
                GameObject obj = GameObject.Instantiate(handler.Result);
                AudioCrtl.Instance.SetAudio(obj.GetComponent<AudioSource>());
                GameObject.DontDestroyOnLoad(obj);
                Count++;
            }
        });
    }

    public override void UpdataState()
    {
        if(Count==5)
            SceneFSM.Instance.ChangeState(SceneState.EnterBeginSceneState);
    }

    public override void ExistState()
    {
         Count = 0;
          UnityEngine.Debug.Log("LoadingAssetsState Exist");
    }
}