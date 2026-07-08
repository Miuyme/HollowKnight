using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecoilPlayer : PlayerStates
{
    private Vector2 dir;//»÷ÍË·½Ïò
    private Vector2 dirUp = Vector2.up;
    private Vector2 dirRight = new Vector2(1, 0);
    private Vector2 dirLeft = new Vector2(-1, 0);
    private float verticalTime=0.3f;
    private float horizontalTime=0.1f;
    private float timer;
    private float time;

    public RecoilPlayer(StateMachine SM):base(SM)
    {

    }
    public override void Enter(Chara chara)
    {
        timer = 0;
        if (PSM.isDown)
        {
            dir = dirUp;
            time = verticalTime;
            PSM.RefreshJump(2);
            PSM.RefreshDash();
        }
        else
        {
            dir = PSM.stateChecker.faceDir > 0 ? dirLeft : dirRight;
            time = horizontalTime;
        }
        chara.rb.AddForce(dir * 8, ForceMode2D.Impulse);
    }

    public override void UpDate(Chara chara)
    {
        if(timer>=time)
        {
            PSM.SwitchState("idle");
        }
        timer += Time.deltaTime;
    }
}
