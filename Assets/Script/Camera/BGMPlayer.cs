using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    public CharaAudios bgms;
    public bool canPlay=true;
    public bool isPlaying = true;
    private AudioSource audioSource;
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        GameManager.Instance.OnEndSwitchScene += SwitchBGM;
    }
    private void Update()
    {
        if(canPlay&&!isPlaying)
        {
            isPlaying = true;
            audioSource.Play();
        }
        if(!canPlay&&isPlaying)
        {
            isPlaying = false;
            audioSource.Pause();
        }
    }
    private void SwitchBGM()
    {
        string BGMName = GameManager.Instance.checkPoint.GetComponent<CheckPoints>().BGMName;
        foreach(var a in bgms.audioClips)
        {
            if (a.name == BGMName)
                audioSource.clip = a.audioClip;
            audioSource.Play();
            canPlay = true;
        }
    }

    
}
