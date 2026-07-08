
using UnityEngine;

public class H_Run : BossState
{
    private float moveX;
    private Transform transform;
    private HornetController hc;
    private Vector2 moveDir;
    public H_Run(Boss b) : base(b) { transform = b.GetComponent<Transform>(); hc = controller as HornetController; }
    
    public override void Enter(Chara chara)
    {
        chara.animator.SetBool("isRun", true);
        //Debug.Log(chara.animator.GetBool("isRun"));
        float minX = Mathf.Min(transform.position.x, hc.walkRange.transform.position.x);
        float maxX= Mathf.Max(transform.position.x, hc.walkRange.transform.position.x);
        moveX = Random.Range(minX, maxX);
        
        //Debug.Log("-------------------------");
        //Debug.Log("walkrange: " + hc.walkRange.transform.position.x);
        //Debug.Log("moveX: " + moveX);
        //Debug.Log("Pos: " + transform.position.x);
        moveDir = moveX < transform.position.x ? Vector2.left : Vector2.right;
        //Debug.Log("moveDir: "+moveDir);
        //Debug.Log("-------------------------");
       
    }

    public override void UpDate(Chara chara)
    {
        //Debug.Log("distance:" + Mathf.Abs(chara.transform.position.x - moveX));
        if (Mathf.Abs(chara.transform.position.x - moveX) < 0.1f||hc.wallCheck)
        {
            controller.sm.SwitchState("idle");
            return;
        }
        chara.rb.velocity = moveDir * chara.moveSpeed;

        //Debug.Log(moveDir * chara.moveSpeed);
        //Debug.Log(chara.rb.velocity);
    }

    public override void Exit(Chara chara)
    {
        chara.animator.SetBool("isRun", false);
        chara.rb.velocity = Vector2.zero;
    }
}
