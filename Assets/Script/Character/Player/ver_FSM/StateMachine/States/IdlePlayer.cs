using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdlePlayer : PlayerStates
{
    public IdlePlayer(StateMachine SM) :base(SM)
    {
        
    }
    
    public override void Enter(Chara chara)
    {
        Debug.Log("enter idle");
        PSM.canRotate = true;
        chara.rb.velocity = Vector2.zero;

        //◊ ‘¥÷ÿ÷√
        if (PSM.stateChecker.IsGround)
        {
            PSM.RefreshJump(1);
        }
        chara.audioSource.clip = null;
    }

    public override void UpDate(Chara chara)
    {
        if (PSM.stateChecker.InputDash)
        {
            PSM.SwitchState("dash");
            return;
        }
        if (!PSM.stateChecker.IsGround)
        {
            PSM.SwitchState("fall");
            return;
        }
        if (PSM.stateChecker.EnterJump)
        {
            PSM.SwitchState(PSM.CallJump());
            return;
        }
        if (PSM.stateChecker.InputX != 0)
        {
            PSM.SwitchState("walk");
            return;
        }
    }

    public override void Exit(Chara chara)
    {
        
    }

}
