using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CharaAudios;

[RequireComponent(typeof(Rigidbody2D))]
public class Chara : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;
    public AudioSource audioSource;
    [SerializeField]
    private  CharaAudios audios_SO;
    public Dictionary<string,AudioClip> audioClips=new();
    //×´Ì¬²ÎÊý
    public float moveSpeed;
    public float downSpeed;
    public float currentHP;
    public float currentMana=0;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        audioSource= GetComponentInChildren<AudioSource>();

        if (audios_SO != null)
        {
            foreach (var unit in audios_SO.audioClips)
            {
                audioClips.Add(unit.name, unit.audioClip);
            }
        }
    }
    
}
