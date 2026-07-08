using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    private PlayerInputControl playerInput;

    public float deadZoneX;
    public float deadZoneY;
    public float offsetX;
    public float offsetY;

    private void Start()
    {
        playerInput = target.GetComponent<StateChecker>().GetInput();
    }
    private void LateUpdate()
    {
        Follow();
    }

    private void Follow()
    {
        float x = 0;
        float y = 0;
        if(Mathf.Abs(target.position.x-transform.position.x)>deadZoneX)
        {
            int sign = target.position.x - transform.position.x >= 0 ? 1 : -1;
            x = target.position.x - transform.position.x +(-1*sign) *deadZoneX;
        }
        if(Mathf.Abs(target.position.y-transform.position.y)>deadZoneY)
        {
            int sign= target.position.y - transform.position.y >= 0 ? 1 : -1;
            y= target.position.y - transform.position.y + (-1 * sign) * deadZoneY;
        }
        
        transform.position=new Vector3(transform.position.x+x+offsetX,transform.position.y+y+offsetY,transform.position.z);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 deadZone = new Vector3(deadZoneX*2, deadZoneY*2, 0);
        Gizmos.DrawWireCube(transform.position,deadZone);
    }
}
