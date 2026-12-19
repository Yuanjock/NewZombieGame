using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using XLua;

[LuaCallCSharp]
public enum EventType
{
    None,
    UpdateHeart,
    CheakAccountResponseMsg,
    RegisterAccountResponseMsg,
    GetAllHeroDataResponseMsg,
    AddHeroMsg,
    GetPlayerMoneyMsg,
    ChangePlayerMoneyMsg,
    PlayerDataChange,
    UpdateSelectUI,
    PlayerRoleInit,
    StartCreateMonster,
    UpdateBattleUIHP,
    UpdateBattleUIWaves,
    GameOver
}
[LuaCallCSharp]
public interface IEventInfo { };
[LuaCallCSharp]
public class EventInfo<T> : IEventInfo
{
    public Action<T> Action;
    public EventInfo(Action<T> action) { Action = action; }
}

[LuaCallCSharp]
public class EventCenter : SingletonMono<EventCenter>
{
    private Dictionary<EventType,UnityAction> eventDic = new Dictionary<EventType, UnityAction>();
    private Dictionary<EventType,IEventInfo> eventWithData = new Dictionary<EventType,IEventInfo>();
    public void RegisterEvent(EventType type, UnityAction callBack)
    {
        if (!eventDic.ContainsKey(type))
        {
            eventDic.Add(type, null);
        }
        eventDic[type] += callBack;
    }

    public void RegisterEvent<T>(EventType type, Action<T> callBack)
    {
        if (!eventWithData.ContainsKey(type))
        {
            eventWithData.Add(type, new EventInfo<T>(callBack));
            return;
        }
        (eventWithData[type] as EventInfo<T>).Action += callBack;
    }

    //lua侧专用
    public void RegisterEventIntLua(EventType type, System.Action<int> callBack)
    {
        RegisterEvent<int>(type,callBack);
    }

    public void UnRegisterEvent(EventType type, UnityAction callBack)
    {
        if(eventDic.ContainsKey(type))
            eventDic[type] -= callBack;
    }

    public void UnRegisterEvent<T>(EventType type, Action<T> callBack)
    {
        if (eventWithData.ContainsKey(type))
            (eventWithData[type] as EventInfo<T>).Action -= callBack;
    }
    //lua
    public void UnRegisterEventIntLua(EventType type, Action<int> callBack)
    {
        UnRegisterEvent<int>(type,callBack);
    }

    public void EventTrigger(EventType type)
    {
        if(eventDic.ContainsKey(type))
            eventDic[type]?.Invoke();
    }

    public void EventTrigger<T>(EventType type, T data)
    {
        if(eventWithData.ContainsKey(type))
            (eventWithData[type] as EventInfo<T>).Action?.Invoke(data);
    }

    public void Clear()
    {
        eventDic.Clear();
        eventWithData.Clear();
        eventDic = null;
        eventWithData = null;
    }
}
