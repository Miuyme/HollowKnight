using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;


public class FallPlayer : PlayerStates
{
    private float speed;
    private float xSpeed;
    private float currentSpeed;
    
    public FallPlayer(float speed,float xSpeed, StateMachine SM):base(SM)
    {
        this.speed = speed;
        this.xSpeed = xSpeed;
    }

    public override void Enter(Chara chara)
    {
        Debug.Log("enter fall");
        currentSpeed = 3f;
        if (PSM.JumpCount == 1)
            PSM.JumpCount = 2;
    }
    public override void UpDate(Chara chara)
    {
        PSM.MoveX(xSpeed, PSM.stateChecker.InputX);
        currentSpeed += 12f * Time.deltaTime;
        currentSpeed = Mathf.Min(currentSpeed,speed);
        //Debug.Log(currentSpeed);
        PSM.MoveY(currentSpeed, -1);

        chara.animator.SetBool("onGround",PSM.stateChecker.IsGround);

        if (PSM.stateChecker.EnterJump)
        { 
            PSM.SwitchState(PSM.CallJump());
            return;
        }
        if (PSM.stateChecker.IsGround)
        {
            PSM.SwitchState("idle");
            return;
        }
        if (PSM.stateChecker.InputDash&&PSM.dashCount>0)
        {
            PSM.SwitchState("dash");
            return;
        }
        if(PSM.stateChecker.InputX!=0&&PSM.stateChecker.CanClimb)
        {
            PSM.SwitchState("wallSlide");
            return;
        }
    }
    public override void Exit(Chara chara)
    {
        
    }

    
}
