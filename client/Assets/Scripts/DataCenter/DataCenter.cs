using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using XLua;
public class DataCenter : SingletonManager<DataCenter>
{
    public SoundData soundData;
    public List<HeroData> heroDataList;
    //玩家数据
    public PlayerData playerData;
    public int nowSelectId = -1;


    private DataCenter(){}

    public void Init()
    {
        playerData = new PlayerData();
        soundData = JsonMrg.Instance.LoadData<SoundData>("SoundData");
        heroDataList = JsonMrg.Instance.LoadData<List<HeroData>>("HeroData");
        EventCenter.Instance.RegisterEvent<List<int>>(EventType.GetAllHeroDataResponseMsg,InitPlayerOwns);
        EventCenter.Instance.RegisterEvent<int>(EventType.GetPlayerMoneyMsg,GetPlayerMoney);
        EventCenter.Instance.RegisterEvent<int>(EventType.AddHeroMsg,AddHero);
    }

    public void InitPlayerOwns(List<int> data)
    {
        playerData.playerOwns = data;
    }

    public void GetPlayerMoney(int money)
    {
        playerData.money = money;
    }

    public void ChangePlayerMoney(List<int> data)
    {
        if(data.Count<3)
            return;
        if(data[2] != 200)
            return;
        playerData.money = data[0];
    }

    private void AddHero(int id)
    {
        playerData.AddHero(id);
        EventCenter.Instance.EventTrigger(EventType.UpdateSelectUI);
    }

    public void ChangeMusicValue(float value)
    {
        soundData.MusicValue = value;
        //Debug.Log("soundData.MusicValue"+value);
        AudioCrtl.Instance.ChangeValue(soundData);
        JsonMrg.Instance.SaveData(soundData,"SoundData");
    }

    public void ChangeMusicMute(bool value)
    {
        soundData.MusicMute = value;
        //Debug.Log("soundData.MusicMute"+value);
         AudioCrtl.Instance.ChangeValue(soundData);
        JsonMrg.Instance.SaveData(soundData,"SoundData");
    }

    public void ChangeSoundValue(float value)
    {
        soundData.SoundValue = value;
        //Debug.Log("soundData.SoundValue"+value);
         AudioCrtl.Instance.ChangeValue(soundData);
        JsonMrg.Instance.SaveData(soundData,"SoundData");
    }

    public void ChangeSoundMute(bool value)
    {
        soundData.SoundMute = value;
        //Debug.Log("soundData.SoundMute"+value);
         AudioCrtl.Instance.ChangeValue(soundData);
        JsonMrg.Instance.SaveData(soundData,"SoundData");
    }

    public void Clear()
    {
        EventCenter.Instance.UnRegisterEvent<List<int>>(EventType.GetAllHeroDataResponseMsg,InitPlayerOwns);
        EventCenter.Instance.UnRegisterEvent<int>(EventType.GetPlayerMoneyMsg,GetPlayerMoney);
    }
}
