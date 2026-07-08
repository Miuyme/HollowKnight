using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallSlidePlayer : PlayerStates
{
    private float speed;
    public WallSlidePlayer(float speed,StateMachine SM):base (SM)
    {
        this.speed = speed;
    }
    public override void Enter(Chara chara)
    {
        chara.animator.SetBool("onWall",true);
        PSM.dashCount = 1;
        PSM.JumpCount = 1;
        CharaAudios.PlayAudioWithName(chara,"wallSlide",true);
    }
    public override void UpDate(Chara chara)
    {
        
        chara.rb.velocity = new Vector2(0,-speed);
        if(PSM.stateChecker.EnterJump)
        {
            PSM.SwitchState("wallJump");
            return;
        }
        if(PSM.stateChecker.InputDash)
        {
            PSM.SwitchState("dash");
            return;
        }
        if(PSM.stateChecker.IsGround)
        {
            chara.animator.SetBool("onGround", true);
            PSM.SwitchState("idle");
            return;
        }
        if(!PSM.stateChecker.IsWall)
        {
            PSM.SwitchState("fall");
            return;
        }
    }
    public override void Exit(Chara chara)
    {
        chara.animator.SetBool("onWall", false);
        CharaAudios.EndAudioPlay(chara);
    }

}
