using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnHitPlayer : PlayerStates
{
    private Transform hurtSource;
    private Vector3 dir;
    private float waitTime=0.2f;
    private float enterTime;
    public OnHitPlayer(StateMachine sm) : base(sm){ PSM.GetComponent<Player>().OnHit += GetHurtSource; }
    public override void Enter(Chara chara)
    {
        chara.animator.SetTrigger("hurt");
        if (hurtSource == null)
            Debug.Log("nnnn");
        Transform trans = PSM.GetComponent<Transform>();
        enterTime = Time.time;
        dir = (trans.position - hurtSource.position).normalized;
        chara.rb.velocity = dir * 8;
        CharaAudios.PlayAudioWithName(chara, "onHit", false);
    }
    public override void UpDate(Chara chara)
    {
        if (Time.time - enterTime > waitTime)
            PSM.SwitchState("idle");
    }
    public override void Exit(Chara chara)
    {
        hurtSource = null;
    }
    public void GetHurtSource(Transform transform)
    {
        hurtSource = transform;
    }
}
