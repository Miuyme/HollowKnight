using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BossEvent : MonoBehaviour
{
    public GameObject BOSS;
    public List<GameObject> doors;
    private bool fightStart=false;
    private bool fightEnd=false;
    private EnemyProperty property;
    public Action OnBossFightStart;
    public Action OnBossFightEnd;

    private void Awake()
    {
        //property = BOSS.GetComponent<Boss>().property;
        OnBossFightStart += CloseDoors;
        OnBossFightStart += () => GameObject.Find("BGM").GetComponent<BGMPlayer>().canPlay = true;
        OnBossFightEnd += () => BOSS.SetActive(false);
        OnBossFightEnd += OpenDoors;
        OnBossFightEnd += () => GameObject.Find("BGM").GetComponent<BGMPlayer>().canPlay = false;
    }
    private void Update()
    {
        if(fightEnd)
        {
            fightEnd = false;
            OnBossFightEnd?.Invoke();
        }
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag=="Player"&&!fightStart)
        {
            fightStart = true;
            BOSS.SetActive(true);
            OnBossFightStart?.Invoke();
        }
    }

    public void FightEnd()
    {
        fightEnd = true;
    }
    private void CloseDoors()
    {
        if (doors.Count > 0)
        {
            foreach (var d in doors)
                d.SetActive(true);
        }
    }
    private void OpenDoors()
    {
        if(doors.Count>0)
        {
            foreach (var d in doors)
                d.SetActive(false);
        }
    }
}
