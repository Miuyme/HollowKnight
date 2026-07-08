using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStates : IState
{
    protected PlayerStateMachine PSM;
    public PlayerStates(StateMachine SM)
    {
        PSM = SM as PlayerStateMachine;
    }
    public virtual void Enter(Chara chara)
    {
        
    }

    public virtual void Exit(Chara chara)
    {
        
    }

    public virtual void UpDate(Chara chara)
    {
        
    }
}
