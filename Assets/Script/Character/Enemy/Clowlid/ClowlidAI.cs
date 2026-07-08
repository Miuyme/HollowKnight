using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ClowlidStateMachine))]
public class ClowlidAI : MonoBehaviour
{
    [SerializeField]
    private Transform groundChecker;
    [SerializeField]
    private float groundCheckRadius;
    [SerializeField]
    private Transform wallChecker;
    [SerializeField]
    private float wallCheckRadius;
    [SerializeField]
    private Transform walkChecker;
    [SerializeField]
    private float walkCheckRadius;
    private ClowlidStateMachine SM;

    private bool canWalk;
    private bool onGround;
    private bool isWall;

    public int FaceDir { get; private set; }
    private MyTrigger rotateTrigger;
    private void Awake()
    {
        SM = GetComponent<ClowlidStateMachine>();
        rotateTrigger = new MyTrigger();
    }

    private void Update()
    {
        canWalk = Physics2D.OverlapCircle(walkChecker.position,walkCheckRadius, LayerMask.GetMask("Ground"));
        onGround= Physics2D.OverlapCircle(groundChecker.position, groundCheckRadius, LayerMask.GetMask("Ground"));
        isWall= Physics2D.OverlapCircle(wallChecker.position, wallCheckRadius, LayerMask.GetMask("Ground"));
        FaceDir = transform.forward.z > 0 ? -1 : 1;
        if (onGround && rotateTrigger.Onenter(isWall || !canWalk))
            SM.SwitchState("rotate");
    }

    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundChecker.position, groundCheckRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(wallChecker.position, wallCheckRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(walkChecker.position, walkCheckRadius);
    }
}
