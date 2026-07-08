using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Enemies;
public class ClowlidStateMachine : StateMachine
{
    private Clowlid clowlid;
    public ClowlidAI ai;

    override protected void Awake()
    {
        base.Awake();
        clowlid = GetComponent<Clowlid>();
        ai = GetComponent<ClowlidAI>();
        chara = clowlid;


        states.Add("walk", new ClowlidWalk(clowlid.moveSpeed,this));
        Init("walk");
    }
}
