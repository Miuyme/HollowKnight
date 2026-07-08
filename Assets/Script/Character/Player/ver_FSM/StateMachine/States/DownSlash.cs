using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownSlash : PlayerStates
{
    private float enterTime;
    
    public DownSlash(StateMachine SM) : base(SM) { }

    public override void Enter(Chara chara)
    {
        enterTime = Time.time;

        chara.rb.velocity = new Vector2(chara.rb.velocity.x, 10);
        chara.rb.gravityScale = 1.3f;
    }
    public override void UpDate(Chara chara)
    {
        Player player = chara as Player;
        PSM.MoveX(player.moveSpeed, PSM.stateChecker.InputX);
        if (Time.time - enterTime > 0.2f)
            PSM.SwitchState("fall");
    }
    public override void Exit(Chara chara)
    {
        chara.rb.gravityScale = 0;
    }

}
