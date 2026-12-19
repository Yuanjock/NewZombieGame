using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    /// <summary>
    /// 是否已存在单例，注意：这里必须是属性而不是字段。
    /// 静态字段的初始化表达式只在类型首次被访问时执行一次，
    /// 那时 instance 还是 null，所以 HasInstance 会被永久定格为 false，
    /// 导致 OnDestroy 里以它为守卫的注销逻辑永远不会执行（跨场景残留事件监听）。
    /// 属性是每次访问时求值，才能反映 instance 的真实状态。
    /// </summary>
    public static bool HasInstance => instance != null;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                // 惰性创建：如果调用方在 OnDestroy/退出阶段访问 Instance，
                // 会把已经销毁的单例"复活"成一个新对象（Unity 会报 objects not cleaned up）
                // 所以销毁流程里必须先判断 HasInstance，再决定要不要访问 Instance
                GameObject obj = new GameObject(typeof(T).Name);
                instance = obj.AddComponent<T>();
                DontDestroyOnLoad(obj);
            }
            return instance;
        }
    }

}
