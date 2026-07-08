using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClowlidStates : IState
{
    protected ClowlidStateMachine SM;
    public ClowlidStates(StateMachine SM)
    {
        this.SM = SM as ClowlidStateMachine;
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
