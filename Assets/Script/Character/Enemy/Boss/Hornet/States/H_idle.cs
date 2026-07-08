using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class H_idle : BossState
{
    private float enterTime;
    public H_idle(Boss b) : base(b) { boss = b; }
    public override void Enter(Chara chara)
    {
        enterTime = Time.time;
        controller.SetNextSkill();
        chara.audioSource.clip = null;
    }

    public override void Exit(Chara chara)
    {
        
    }

    public override void UpDate(Chara chara)
    {
        if (Time.time - enterTime > (controller as HornetController).idleTime)
            controller.DoSkill();
    }
}
