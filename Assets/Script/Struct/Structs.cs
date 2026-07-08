using System;
using System.Collections.Generic;
using UnityEngine;
public struct ControlState
{
    public bool canMove;
    public bool canJump;
    public bool canAttack;

    //public bool canUseSkill;

    public ControlState(bool canMove, bool canJump, bool canAttack)
    {
        this.canMove = canMove;
        this.canJump = canJump;
        this.canAttack = canAttack;
        //this.canUseSkill = canUseSkill;
    }

    public static ControlState origin=new ControlState(true, true, true);
    public static ControlState stun=new ControlState(false, false, false);
}
[Serializable]
public struct PatrolModel
{
    [Serializable]
    public struct PatrolNode
    {
        public Transform point;
        public float waitTime;
    }
    [SerializeField]
    private  List<PatrolNode> patrolNodes;
    private int activeNode;
    
    public PatrolNode GetNextNode()
    {
        if (activeNode + 1 > patrolNodes.Count)
        {
            activeNode = 0;
            return patrolNodes[0]; 
        }
        return patrolNodes[++activeNode];
    }
}



