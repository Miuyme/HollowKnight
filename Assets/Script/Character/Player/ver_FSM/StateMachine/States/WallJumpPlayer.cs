using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WallJumpPlayer : PlayerStates
{
    private float jumpSpeed;
    readonly private float time;
    private float timer;
    private Vector2 dirRight;
    private Vector2 dirLeft;
    private Vector2 jumpDir;
    private MyTrigger jump2Trigger;
    public WallJumpPlayer(float speed,float time,StateMachine SM):base(SM)
    {
        this.jumpSpeed = speed;
        this.time = time;
        time = 0;
        dirLeft = new Vector2(-1, 1).normalized;
        dirRight = new Vector2(1, 1).normalized;
        jump2Trigger = new MyTrigger();
    }
    public override void Enter(Chara chara)
    {
        CharaAudios.PlayAudioWithName(chara,"wallJump",false);
        chara.animator.SetTrigger("jump");
        jumpDir = PSM.stateChecker.faceDir > 0 ? dirLeft : dirRight;
        timer = 0;
        jump2Trigger.SetState(false);
        //旋转相关
        PSM.canRotate = false;//不能通过输入旋转
        chara.animator.GetComponent<SpriteRenderer>().flipX = true;
        PSM.Rotate(-(int)PSM.stateChecker.faceDir);


    }
    public override void UpDate(Chara chara)
    {
        if (PSM.stateChecker.InputDash)
        {
            PSM.SwitchState("dash");
            return;
        }
        if (PSM.stateChecker.InputJump)
        {
            chara.rb.velocity = jumpDir * jumpSpeed;
            timer += Time.deltaTime;
            if(timer>time)
            {
                PSM.EnterWallJump2WithTime(time);
                return;
            }
        }
        else
            PSM.EnterWallJump2WithTime(timer);
    }
    public override void Exit(Chara chara)
    {
        CharaAudios.EndAudioPlay(chara);
    }
}


public class WallJump2Player : PlayerStates
{
    private float jumpSpeed;
    private float time;
    private float timer;
    private Vector2 dirRight;
    private Vector2 dirLeft;
    private Vector2 jumpDir;
    public WallJump2Player(float jumpSpeed,StateMachine SM):base(SM)
    {
        this.jumpSpeed = jumpSpeed;
        dirLeft = new Vector2(-1, 1).normalized;
        dirRight = new Vector2(1, 1).normalized;
    }
    public override void Enter(Chara chara)
    {
        chara.animator.SetBool("isJumping", true);
        chara.animator.GetComponent<SpriteRenderer>().flipX = false;
        
        PSM.JumpCount = 2;
        timer = 0;
        
    }
    public override void UpDate(Chara chara)
    {
        if(PSM.stateChecker.InputX!=0)
            PSM.canRotate = true;
        if (PSM.stateChecker.InputDash)
        {
            PSM.SwitchState("dash");
            return;
        }
        if (PSM.stateChecker.EnterJump)
        {
            PSM.SwitchState(PSM.CallJump());
            return;
        }
        if(timer>time)
        {
            PSM.SwitchState("idle");
            return;
        }
        //计时
        timer += Time.deltaTime;
        //方向判断
        if (PSM.stateChecker.InputX != 0)
        {
            jumpDir = PSM.stateChecker.faceWantDir > 0 ? dirRight : dirLeft;
        }
        else
            jumpDir = PSM.stateChecker.faceDir > 0 ? dirRight : dirLeft;
        //跳跃
        chara.rb.velocity = jumpDir * jumpSpeed;
    }
    public override void Exit(Chara chara)
    {
        chara.animator.SetBool("isJumping", false);
        PSM.canRotate = true;
    }
    public void SetTime(float time)
    {
        this.time = time;
    }
    
}
