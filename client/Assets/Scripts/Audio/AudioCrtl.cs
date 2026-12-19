using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AudioCrtl : SingletonManager<AudioCrtl>
{
    private SoundData soundData;
    private AudioCrtl(){}

    private AudioSource musicAudio;
    private AudioSource soundAudio;
    private List<AudioClip> clips;
    public  void SetAudio(AudioSource audio)
    {
        if(audio.gameObject.name == "MusicAudio(Clone)")
            musicAudio = audio;
        else if(audio.gameObject.name == "SoundAudio(Clone)")
            soundAudio = audio;
    }
    public void init()
    {
        soundData = DataCenter.Instance.soundData;
        if(soundData != null&& musicAudio!= null && soundAudio!=null)
        {
            musicAudio.volume = soundData.MusicValue;
            musicAudio.mute = !soundData.MusicMute;
            soundAudio.volume = soundData.SoundValue;
            soundAudio.mute = !soundData.SoundMute;
        }
        var name = new List<string>{"AudioClip"};
        ABLoader.Instance.LoadAssetsAsync<AudioClip>(name,
        (hanler) =>
        {
            if(hanler.Count!= 0)
            {
                clips = new List<AudioClip>(hanler);
                for(int i = 0;i<clips.Count;i++)
                {
                    if(clips[i].name == "MeunBK")
                    {
                        musicAudio.clip = clips[i];
                        musicAudio.Play();
                    }
                    if(clips[i].name == "Fire")
                    {
                        soundAudio.clip = clips[i];
                    }
                        
                }
            }
        }, UnityEngine.AddressableAssets.Addressables.MergeMode.Union);

    }
    public void ChangeValue(SoundData data)
    {
        musicAudio.volume = data.MusicValue;
        musicAudio.mute = !data.MusicMute;
        soundAudio.volume = data.SoundValue;
        soundAudio.mute = !data.SoundMute;
    }

    public void PlaySound()
    {
        if(soundAudio.clip != null)
            soundAudio.Play();
    }
}
