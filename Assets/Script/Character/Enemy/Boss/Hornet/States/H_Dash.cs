using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class H_Dash : BossState
{
    private float enterTime;
    private bool canDash;
    private Vector2 dashDir;
    public H_Dash(Boss b) : base(b) { }

    public override void Enter(Chara chara)
    {
        chara.animator.SetTrigger("dash");
        CharaAudios.PlayAudioWithName(chara, "dash", false);
        enterTime = Time.time;
        canDash = false;
        dashDir = boss.GetPlayerDir();
        controller.canRotate = false;
    }
    public override void UpDate(Chara chara)
    {
        float timer = Time.time - enterTime;
        if (timer > 0.75f)
        {
            if(!canDash)
            {
                chara.rb.velocity =  dashDir* 11;
            }
            if(timer>1.5f)
            {
                chara.animator.SetTrigger("dashEnd");
                chara.rb.velocity = Vector2.zero;
                controller.sm.SwitchState("idle");
                return;
            }
        }
        
    }

    public override void Exit(Chara chara)
    {
        controller.canRotate = true;
    }

}
