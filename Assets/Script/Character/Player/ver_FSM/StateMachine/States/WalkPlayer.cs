using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkPlayer : PlayerStates
{
    private float x;
    private float speed;
    public WalkPlayer(float speed,StateMachine SM):base(SM)
    {
        this.speed = speed;
    }
    public override void Enter(Chara chara)
    {
        Debug.Log("enter Walk");
        chara.audioSource.clip = chara.audioClips["walk"];
        chara.audioSource.loop = true;
        chara.audioSource.Play();
        x = PSM.stateChecker.InputX;
        if (x != PSM.stateChecker.faceDir && x !=0)//每次转身都只会在进入阶段发生
        {
            chara.animator.SetTrigger("rotate");
            PSM.canRotate = false;
        }
        if(x == PSM.stateChecker.faceDir && x != 0)
        {
            chara.animator.SetTrigger("walkEnter");
        }
        chara.animator.SetBool("isWalking", true);
    }

    public override void UpDate( Chara chara)
    {
        x = PSM.stateChecker.InputX;
        if (!PSM.stateChecker.IsGround)
        {
            PSM.SwitchState("fall");
            return;
        }
        if (x!=0)
        {
            PSM.MoveX(speed,PSM.stateChecker.faceWantDir);
            
            if (x == PSM.stateChecker.faceDir)
                PSM.canRotate = true;
        }
        else
            PSM.SwitchState("idle");
        if(PSM.stateChecker.EnterJump)
        {
            PSM.SwitchState(PSM.CallJump());
        }
        if (PSM.stateChecker.InputDash)
        {
            PSM.SwitchState("dash");
        }
    }
    public override void Exit( Chara chara)
    {
        chara.animator.SetBool("isWalking", false);
        chara.audioSource.clip = null;
    }
}
