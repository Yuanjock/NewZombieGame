using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ABLoader : SingletonMono<ABLoader>
{
    private Dictionary<string, AsyncOperationHandle> dicAssets;
    private Dictionary<string, int> dicCounts;
    private void Awake()
    {
        dicAssets = new Dictionary<string, AsyncOperationHandle>();
        dicCounts = new Dictionary<string, int>();
    }
    public void AsyncLoadAssets<T>(string name,Action<AsyncOperationHandle<T>> callBack)
    {
        string keyname = name + "_" + typeof(T).Name;
        AsyncOperationHandle<T> handle;
        

        //如果已经存在资源
        if (dicAssets.ContainsKey(keyname))
        {
            handle = dicAssets[keyname].Convert<T>();
            if (handle.IsDone)
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    dicCounts[keyname] += 1;
                    callBack(handle);
                } 
                else
                {
                    print(keyname + "资源加载失败");
                    if (dicAssets.ContainsKey(keyname))
                        dicAssets.Remove(keyname);
                }
            }
            else
            {
                handle.Completed += (handle) =>
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        callBack(handle);
                        dicCounts[keyname] += 1;
                    }
                    else
                    {
                        if (dicAssets.ContainsKey(keyname))
                            dicAssets.Remove(keyname);
                    }
                };
            }
            return;
        }



        handle =  Addressables.LoadAssetAsync<T>(name);
        handle.Completed += (handle) => 
        {
            if (handle.Status == AsyncOperationStatus.Succeeded) 
            {
                callBack(handle);
            }
            else
            {
                if(dicAssets.ContainsKey(keyname))
                    dicAssets.Remove(keyname);
            }
        };
        dicAssets.Add(keyname, handle);
        dicCounts.Add(keyname, 1);
    }

    public void Release<T>(string name)
    {
        string keyname = name + "_" + typeof(T).Name;
        if (dicAssets.ContainsKey(keyname))
        {
            if (dicCounts[keyname] != 1)
            {
                dicCounts[keyname]--;
            }
            else
            {
                AsyncOperationHandle<T> handle = dicAssets[keyname].Convert<T>();
                Addressables.Release(handle);
                dicAssets.Remove(keyname);
                dicCounts.Remove(keyname);
            }
           
        }
    }

    public void Clear()
    {
        foreach(var item in dicAssets.Keys)
        {
            Addressables.Release(dicAssets[item]);
            dicAssets.Remove(item);
        }
        dicAssets = null;
        AssetBundle.UnloadAllAssetBundles(true);
        Resources.UnloadUnusedAssets();
        GC.Collect();
    }

    public void LoadAssetsAsync<T>(List<string> tag,Action<IList<T>> callBack, Addressables.MergeMode mode)
    {
        string keyname = null;
        AsyncOperationHandle<IList<T>> handle;
        foreach (string tagname in tag)
        {
            keyname+=tagname+ "_";
        }
        keyname += typeof(T).Name;

        if (dicAssets.ContainsKey(keyname))
        {
            handle = dicAssets[keyname].Convert<IList<T>>();
            if (handle.IsDone)
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    callBack(handle.Result);
                    dicCounts[keyname] += 1;
                }
                else
                {
                    print(keyname + "资源加载失败");
                    if (dicAssets.ContainsKey(keyname))
                        dicAssets.Remove(keyname);
                }
            }
            else
            {
                handle.Completed += (handle) =>
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        dicCounts[keyname] += 1;
                        callBack(handle.Result);
                    }  
                    else
                        dicAssets.Remove(keyname);
                };
            }
            return;
        }


        handle = Addressables.LoadAssetsAsync<T>(tag, (value) => {}, mode, true);
        handle.Completed += (handle) => 
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                callBack(handle.Result);
            }    
            else
                dicAssets.Remove(keyname);
        };
        dicAssets.Add(keyname, handle);
        dicCounts.Add(keyname, 1);
    }

    public void Release<T>(List<string> tag)
    {
        string keyname = null;
        AsyncOperationHandle<IList<T>> handle;
        foreach (string tagname in tag)
        {
            keyname += tagname + "_";
        }
        keyname += typeof(T).Name;
        if (dicAssets.ContainsKey(keyname))
        {
            if (dicCounts[keyname] != 1)
            {
                dicCounts[keyname]--;
            }
            else
            {
                handle = dicAssets[keyname].Convert<IList<T>>();
                Addressables.Release(handle);
                dicAssets.Remove(keyname);
                dicCounts.Remove(keyname);
            }
           
        }
    }

}
