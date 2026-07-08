using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canvas_ : MonoBehaviour
{
    [SerializeField]
    protected GameObject[] panels;
    protected GameObject activePanel;
    [SerializeField]
    protected AudioSource audioSource;
    [SerializeField]
    protected List<AudioClip> audioClips;



    protected virtual void Awake()
    {
        audioSource.loop = false;
        foreach (var p in panels)
        {
            p.SetActive(false);
        }
        activePanel = panels[0];
        activePanel.SetActive(true);
    }


    public void SwitchPanels(int index)
    {
        if (index > panels.Length)
        {
            Debug.Log("out of range");
            return;
        }
        Debug.Log($"index: {index}");
        activePanel.SetActive(false);
        panels[index].SetActive(true);
        activePanel = panels[index];
        Debug.Log("switch");
    }

    public void PlayAudio(ClipName name)
    {

        AudioClip clip = name == ClipName.In ? audioClips[0] : audioClips[1];
        audioSource.PlayOneShot(clip);
    }
}
