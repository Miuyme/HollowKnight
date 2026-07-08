using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saw : Trap
{
    public bool isMove;
    private int dir = 1;//1 s->e,-1 e->s
    public Transform start;
    public Transform end;
    public float moveSpeed;
    public float accelerateTime;
    
    private Vector3 moveDir;
    private float speed=0;
    //Í£Ö¹Ê±¼ä
    public float waitTime;
    private bool isStop;
    private float accelerateDis=>0.5f*moveSpeed*accelerateTime;

    private void Awake()
    {
        
        Debug.Log(moveDir);
    }
    private void Start()
    {
        transform.position = start.position;
    }
    private void Update()
    {
        
    }
    private void FixedUpdate()
    {
        if (isMove)
            SawMove();
    }
    private void SawMove()
    {
        if(!isStop)
        {
            if (dir == 1)
                MoveTo(start, end);
            if (dir == -1)
                MoveTo(end, start);
        }    
    }
    private void MoveTo(Transform start,Transform end)
    {
        float disStart = Vector3.Distance(transform.position, start.position);
        float disEnd = Vector3.Distance(transform.position, end.position);
        moveDir = (end.position - start.position).normalized;

        if (disStart < accelerateDis && disStart < disEnd)
        {
            speed += (moveSpeed / accelerateTime) * Time.fixedDeltaTime;

        }
        if (disEnd < accelerateDis && disEnd < disStart)
        {
            speed = Mathf.Max(speed - (moveSpeed / accelerateTime) * Time.fixedDeltaTime, 0);
            if (speed == 0)
            {
                isStop = true;
                StartCoroutine(WaitForBack(waitTime));
            }
        }
        transform.position += speed * Time.fixedDeltaTime * moveDir;
        
    }

    IEnumerator WaitForBack(float time)
    {
        yield return new WaitForSeconds(time);
        dir = (dir) == 1 ? -1 : 1;
        isStop = false;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(start.position, 0.1f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(end.position, 0.1f);
    }

    
}
