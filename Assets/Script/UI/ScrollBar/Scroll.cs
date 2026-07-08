using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scroll : MonoBehaviour
{
    public string paraName;
    public Scrollbar scrollbar;

    private void Awake()
    {
        scrollbar.onValueChanged.AddListener((value) => { AudioManager.Instance.SetVolume(value, paraName); });
        InitScroll();
    }

    private void InitScroll()
    {
        scrollbar.value = AudioManager.DBToFloat(AudioManager.GetDB(paraName));
    }
}
