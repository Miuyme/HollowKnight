using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class H_Dead : BossState
{
    private float enterTime;
    private Vector3 moveDir;
    public H_Dead(Boss b) : base(b) { }
    public override void Enter(Chara chara)
    {
        HornetController hc = controller as HornetController;
        enterTime = Time.time;
        moveDir = new Vector3(-boss.GetPlayerDir().x, 0.8f, 0).normalized;
        hc.flash.transform.position = chara.transform.position + Vector3.up * 0.5f;
        hc.flash.SetActive(true);
        CharaAudios.PlayAudioWithName(chara, "die", false);
        chara.animator.SetBool("isDead", true);
        chara.rb.velocity = moveDir * 10;
    }
    public override void UpDate(Chara chara)
    {
        HornetController hc = controller as HornetController;
        hc.canRotate = false;
        if (Time.time - enterTime > 0.3f)
            hc.flash.SetActive(false);
        if (Time.time - enterTime > 2f)
        {
            
            controller.sm.Exit();
            GameObject be= GameObject.Find("BossEvent");
            if(be.TryGetComponent<BossEvent>(out BossEvent bossEvent))
            {
                bossEvent.FightEnd();
            }
        }
    }
    public override void Exit(Chara chara)
    {
        //boss.gameObject.SetActive(false);
        
    }
}
