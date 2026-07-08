using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashPlayer : PlayerStates
{
    private float speed;
    private float time;
    private float timer;
    public DashPlayer(float speed,float time, StateMachine SM):base(SM)
    {
        this.speed = speed;
        this.time = time;
        timer = 0;
        
    }
    public override void Enter( Chara chara)
    {
        Debug.Log("enter dash");
        if (PSM.dashCount <= 0 && !PSM.stateChecker.IsGround)
        {
            Debug.Log("Cant Dash");
            PSM.SwitchState("fall");
            return;
        }
        if (PSM.dashCount <= 0 && PSM.stateChecker.IsGround)
        {
            Debug.Log("Cant Dash");
            PSM.SwitchState("idle");
            return;
        }

        chara.audioSource.clip = chara.audioClips["dash"];
        chara.audioSource.loop = false;
        chara.audioSource.Play();
        
        
        PSM.dashCount--;
        PSM.canRotate = false;
        
        timer = 0;
        chara.animator.SetTrigger("dash");
        if (PSM.stateChecker.InputX != 0)
        {
            PSM.Rotate(PSM.stateChecker.faceWantDir);
        }
        if (PSM.stateChecker.CanClimb)
        {
            PSM.Rotate(-(int)PSM.stateChecker.faceDir);
            chara.rb.velocity = new Vector2(-speed * PSM.stateChecker.faceDir, 0);
            return;
        }
        if (PSM.stateChecker.InputX != 0)
        {
            chara.rb.velocity = new Vector2(speed * PSM.stateChecker.faceWantDir, 0);
        }
        else
            chara.rb.velocity = new Vector2(speed * PSM.stateChecker.faceDir, 0);
    }
    public override void UpDate( Chara chara)
    {
        if (timer < time)
            timer += Time.deltaTime;
        else
            PSM.SwitchState("idle");
    }
    public override void Exit(Chara chara)
    {
        PSM.canRotate = true;

    }

    
}
