using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="NewAudios",menuName ="SO/Audios")]

public class CharaAudios : ScriptableObject
{
    [Serializable]
    public class AudioUnit
    {
        public string name;
        public AudioClip audioClip;
    }
    public List<AudioUnit> audioClips = new();

    public static void PlayAudioWithName(Chara chara,string name,bool loop)
    {
        chara.audioSource.clip = chara.audioClips[name];
        chara.audioSource.loop = loop;
        chara.audioSource.Play();
    }
    public static void EndAudioPlay(Chara chara)
    {
        chara.audioSource.clip = null;
    }
}

