using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Chara
{
    public StateChecker stateChecker;
    public PlayerProperty property;
    [Header("jump Ù–‘")]
    public float jumpSpeed;
    public float jumpTime;
    public bool canJumpTwice;
    public float twiceJumpTime;
    public int MaxJumpCount;
    [Header("Dash Ù–‘")]
    public float dashSpeed;
    public float dashCD;
    public float dashTime;
    [Header("wall Ù–‘")]
    public float wallSlideSpeed;
    public float wallJumpSpeed;

    

    public event Action<Transform> OnHit;
    public event Action Die;

    public ControlState controlState = ControlState.origin;
    protected override void Awake()
    {
        base.Awake();
        Die += () => gameObject.SetActive(false);
        if(GameManager.Instance!=null)
            Die += GameManager.Instance.Respawn;
    }
    private void OnEnable()
    {
        currentHP = property.MaxHealthPoint;
        currentMana = 0;
    }
    
    public void BeHurt(Transform Attacker,float damage)
    {
        currentHP = Mathf.Max(0, currentHP -= damage);
        OnHit?.Invoke(Attacker);
        PlayerStateMachine psm = GetComponent<PlayerStateMachine>();
        psm.SwitchState("onHit");
        if(currentHP==0)
        {
            Die?.Invoke();
        }
    }

    
}
