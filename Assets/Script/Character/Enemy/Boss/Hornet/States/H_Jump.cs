using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class H_Jump : BossState
{
    private float jumpVy;
    private float jumpVx;
    private Vector3 playerPos;
    private float enterTime1;//正式跳跃的参照
    private float enterTime2;//释放灵丝风暴的参照
    private float enterLandTime;
    private bool spelled;//是否释放了技能
    private int phase;
    private float upTime;
    private HornetController hc=>controller as HornetController;
    public H_Jump(Boss b) : base(b) { }

    public override void Enter(Chara chara)
    {
        upTime= Mathf.Sqrt( 2 * hc.jumpHeight / 9.8f);
        jumpVy = upTime*9.8f;
        playerPos = GameManager.Instance.player.transform.position;
        MyLog.LogPrint("playerPos", playerPos);
        jumpVx = (playerPos.x - chara.transform.position.x) / (2 * upTime);
        phase = 1;
        enterTime1 = Time.time;
        chara.animator.SetTrigger("jump");
        spelled = false;
        chara.animator.SetBool("onGround", false);
        controller.canRotate = false;
    }

    public override void UpDate(Chara chara)
    {
        switch(phase)
        {
            case 1:
                if (Time.time - enterTime1 > 0.34f)
                { 
                    phase = 2;
                    chara.rb.velocity = new Vector3(jumpVx, jumpVy, 0);
                    CharaAudios.PlayAudioWithName(chara, "startJump", false);
                }
                break;
            case 2:
                if(Vector3.Distance(chara.transform.position,playerPos)<2.2f|| Time.time - enterTime1 > 2*upTime)
                {
                    phase = 3;
                    chara.animator.SetTrigger("doSphere");
                    CharaAudios.PlayAudioWithName(chara, "sphere", false);
                    enterTime2 = Time.time;
                    chara.rb.velocity = Vector3.zero;
                }
                
                break;
            case 3:
                chara.rb.velocity = Vector3.zero;
                if (Time.time - enterTime2 > 0.59f&&!spelled)
                {  
                    hc.Sphere.GetComponent<Animator>().SetTrigger("sphere");
                    chara.animator.SetTrigger("doSphere2");
                    spelled = true;
                }
                if (Time.time - enterTime2 > 0.92f)
                    phase = 4;
                break;
            case 4:
                if (hc.groundCheck)
                {
                    chara.animator.SetBool("onGround", true);
                    enterLandTime = Time.time;
                    phase = 5;
                }

                break;
            case 5:
                if (Time.time - enterLandTime > 0.25f)
                    controller.sm.SwitchState("idle");
                break;
        }
    }
    public override void Exit(Chara chara)
    {
        controller.canRotate = true;
    }
}
