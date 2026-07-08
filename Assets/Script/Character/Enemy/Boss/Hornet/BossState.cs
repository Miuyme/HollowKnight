using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossState : IState
{
    protected BossController controller;
    protected Boss boss;
    public BossState(Boss boss)
    {
        controller = boss.GetComponent<BossController>();
        this.boss = boss;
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
