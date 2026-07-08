using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class H_Throw : BossState
{
    private int phase;
    private Vector2 throwDir;
    private float enterTime;
    private GameObject needle;
    private bool enter2;//首次进入状态2的标志（可不用，在状态1退出时设置状态2相关数值即可）
    public H_Throw(Boss b) : base(b) { needle = GameObject.Find("Needle");needle?.SetActive(false); }

    public override void Enter(Chara chara)
    {
        if(needle==null)
            needle = GameObject.Find("Needle");
        MyLog.LogPrint("needleName:", needle.name);
        phase = 1;
        throwDir = boss.GetPlayerDir();
        controller.canRotate = false;
        chara.animator.SetTrigger("throw1");
        enterTime = Time.time;
        enter2 = true;
    }
    public override void UpDate(Chara chara)
    {
        switch(phase)
        {
            case 1:
                if(Time.time-enterTime>0.84f)
                {
                    phase = 2;
                    chara.animator.SetTrigger("throw2");
                    CharaAudios.PlayAudioWithName(chara, "throw", false);
                }
                break;
            case 2:
                if(enter2)
                {
                    enter2 = !enter2;
                    needle.transform.position = boss.GetComponent<HornetController>().needlePos.position;
                    
                    needle.GetComponent<Needle>().moveDir = throwDir;
                    needle.SetActive(true);
                    needle.GetComponent<Needle>().gameObject.SetActive(true);
                }
                if (Time.time - enterTime > 1.34f)
                {
                    phase = 3;
                    boss.GetComponent<HornetController>().thread.SetActive(true);
                    chara.animator.SetTrigger("throw3");
                }
                break;
            case 3:
                if (Time.time - enterTime > 1.84f)
                {

                    controller.sm.SwitchState("idle");
                }
                break;
        }
    }
    public override void Exit(Chara chara)
    {
        needle?.SetActive(false);
        controller.canRotate = true;
    }
}
