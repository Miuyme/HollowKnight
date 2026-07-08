using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPlayer : PlayerStates
{
    private float speed;
    private float currentSpeed;
    private float xSpeed;
    private float time;
    private float waitTime;
    private float timer;
    private float waitTimer;
    private float decelerateTime;
    public JumpPlayer(float speed,float time ,float waitTime,float xSpeed,StateMachine SM):base(SM)
    {
        this.speed = speed;
        this.time = time;
        this.waitTime = waitTime;
        this.xSpeed = xSpeed;
        timer = 0;
        waitTimer = 0;
        decelerateTime = 0.1f;
    }
    public override void Enter(Chara chara)
    {
        Debug.Log("enter jump");
        //Debug.Log(time);
        chara.animator.SetTrigger("jump");
        chara.animator.SetBool("isJumping",true);
        if(PSM.JumpCount == 1)
        {
            chara.audioSource.clip = chara.audioClips["jump1"];
            chara.audioSource.loop = false;
            chara.audioSource.Play();
        }
        if (PSM.JumpCount==2)
        {
            chara.audioSource.clip = chara.audioClips["jump2"];
            chara.audioSource.loop = false;
            chara.audioSource.Play();
            Transform wings = chara.transform.GetChild(0).GetChild(0);
            wings.GetComponent<Animator>().SetTrigger("fly");
        }
        PSM.JumpCount++;
        timer = 0;
        waitTimer = 0;
        currentSpeed = speed;
    }
    public override void UpDate(Chara chara)
    {
        chara.animator.SetBool("onGround", PSM.stateChecker.IsGround);
        PSM.MoveX(xSpeed,PSM.stateChecker.InputX);
        if (PSM.stateChecker.InputJump)
        {
            if (waitTimer < waitTime)//ÌøÔ¾ÉúÐ§ÑÓ³Ù
                waitTimer += Time.deltaTime;
            else
            {
                if (timer < time - decelerateTime)
                {


                    timer += Time.deltaTime;
                }
                else if (timer > time - 1 && timer < time)
                {
                    currentSpeed -= speed / decelerateTime * Time.deltaTime;
                    timer += Time.deltaTime;
                }
                else
                {
                    currentSpeed = 0;
                    { PSM.SwitchState("idle"); return; }
                }
                PSM.MoveY(currentSpeed, 1);
            }
        }
        else
        {
            PSM.SwitchState("idle");
            return;
        }
        if (PSM.stateChecker.InputDash)
        {
            PSM.SwitchState("dash");
            return;
        }
    }
    public override void Exit(Chara chara)
    {
        chara.animator.SetBool("isJumping", false);
    }
}
