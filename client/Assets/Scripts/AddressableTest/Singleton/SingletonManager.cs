using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

/// <summary>
/// 不继承mono的单例管理器，适用于一些不需要挂载在物体上的类
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class SingletonManager<T> where T : class
{
    private static T instance;

    protected static object lockObj = new object();
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                //双重锁定，保证线程安全
                lock (lockObj)
                {
                    if (instance == null)
                    {
                        ConstructorInfo info = typeof(T).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                            null, Type.EmptyTypes,
                            null);
                        if (info == null)
                            Debug.LogWarning("No private constructor found for " + typeof(T).Name);
                        else
                            instance = (T)info.Invoke(null);

                    }
                }
            }
            return instance;
        }
    }

}
