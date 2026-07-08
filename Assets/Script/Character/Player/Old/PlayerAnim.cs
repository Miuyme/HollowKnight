using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnim
{
    private static readonly int IsWalkHash = Animator.StringToHash("isWalk");
    private Animator animator;
    private PlayerController playerController;

    private bool isWalk;
    

    public PlayerAnim(PlayerController playerController)
    {
        this.playerController = playerController;
        animator = playerController.GetComponentInChildren<Animator>();
    }

    public void SetWalkPara()
    {
        isWalk = playerController.isGrounded && (playerController.rb.velocity.x!=0);

        
        animator.SetBool(IsWalkHash, isWalk);
        animator.SetBool("isGround",playerController.isGrounded);
    }
    public void CallSetTrigger(string triggerName)
    {
        animator.SetTrigger(triggerName);
    }
    public void SetJumpPara(bool v)
    {
        animator.SetBool("isJump",v);
    }
}
