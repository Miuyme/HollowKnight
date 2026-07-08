using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HornetController : BossController
{
    private CanSwitchPhase phase1;
    public float idleTime;
    public float enterTime;

    public Transform walkRange;
    public Transform wallChecker;
    public Transform groundChecker;
    public Transform needlePos;
    
    public bool wallCheck;
    public bool nearCheck;
    public bool groundCheck;

    [Header("jump")]
    public float jumpHeight;
    [Header("effects")]
    public GameObject thread;
    public GameObject Sphere;
    public GameObject flash;
    protected override void Awake()
    {
        base.Awake();
        phase1 = () => boss.currentHP < 0.5 * boss.property.MaxHealthPoint;
        
    }
    private void Start()
    {
        sm.SetStop(true);
        AddSkill("idle");
        AddSkill("run");
        AddSkill("dash");
        AddSkill("throw");
        AddSkill("jump");
        sm.states.Add("dead", boss.skills["dead"]);
        sm.Init("idle");
        sm.SetStop(false);
        boss.OnDie += Dead;
        SetNextSkill();
    }

    private void Update()
    {
        boss.animator.SetFloat("speedY", boss.rb.velocity.y);
        WallCheck();
        GroundCheck();
        FaceToPlayer();
    }

    private void WallCheck()
    {
        wallCheck = Physics2D.OverlapCircle(wallChecker.position, 0.1f,LayerMask.GetMask("Ground"));
    }
    private void GroundCheck()
    {
        groundCheck = Physics2D.OverlapCircle(groundChecker.position, 0.1f, LayerMask.GetMask("Ground"));
        
    }

    public void Dead()
    {
        Vector3 flashPos = new Vector3(transform.position.x, transform.position.y + 1, 0);
        flash.transform.position = flashPos;
        flash.SetActive(true);
        currentSkill = string.Empty;
        //NextSkill = "dead";
        sm.SwitchState("dead");
        MyLog.LogPrint("now State", sm.GetCurrentState());
    }

    
}
