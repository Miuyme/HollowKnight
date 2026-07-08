using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class AudioManager : Singleton<AudioManager>
{
    public AudioMixer GamePlayMixer;
    public AudioMixer UIMixer;

    protected override void Awake()
    {
        base.Awake();
           
        //DontDestroyOnLoad(this.gameObject);
    }
    private void Start()
    {
        LoadAllAudioConfig();
    }
    //设置音量大小
    public void SetVolume(float volume,string name)
    {
        float db = Mathf.Log10(volume) * 20;
        
        if (volume == 0)
            db = -80;
        GamePlayMixer.SetFloat(name, db);

        UIMixer.SetFloat(name, db);
        switch (name)
        {
            case "BGMVolume":
                PlayerPrefs.SetFloat("bgmVolume", db);
                break;
            case "MasterVolume":
                PlayerPrefs.SetFloat("masterVolume", db);
                break;
            case "SFXVolume":
                PlayerPrefs.SetFloat("sfxVolume", db);
                break;
            default:
                break;
        }
    }
    public void LoadAudioConfig(float db, string name)
    {
        GamePlayMixer.SetFloat(name, db);
        UIMixer.SetFloat(name, db);
    }
    public void LoadAllAudioConfig()
    {
        LoadAudioConfig(PlayerPrefs.GetFloat("masterVolume"), "MasterVolume");
        LoadAudioConfig(PlayerPrefs.GetFloat("bgmVolume"), "BGMVolume");
        LoadAudioConfig(PlayerPrefs.GetFloat("sfxVolume"), "SFXVolume");
    }
    public static float DBToFloat(float db)
    {
        return Mathf.Pow(10, db / 20);
    }
    public static float GetDB(string paraName)
    {
        switch(paraName)
        {
            case "BGMVolume":
                return PlayerPrefs.GetFloat("bgmVolume");
            case "MasterVolume":
                return PlayerPrefs.GetFloat("masterVolume");
            case "SFXVolume":
                return PlayerPrefs.GetFloat("sfxVolume");
            default:
                return 0;
        }
    }
}
