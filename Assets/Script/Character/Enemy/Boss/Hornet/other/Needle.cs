using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Needle : MonoBehaviour
{
    public Vector2 moveDir;
    public float speed;
    public float moveTime;
    public bool canMove;
    private bool isAdvance;
    private float startTime;
    private int faceDir;

    private void Awake()
    {
        
    }
    private void OnEnable()
    {
        isAdvance = true;
        faceDir = moveDir.x>0?1:-1;
        transform.rotation = Quaternion.Euler(0, 90 + faceDir*90, 0);
        startTime = Time.time;
    }
    private void Update()
    {
    }
    private void FixedUpdate()
    {
        if (isAdvance)
        {
            transform.position += moveDir.V2ToV3() * speed * Time.fixedDeltaTime;
        }
        else
        {
            transform.position -= moveDir.V2ToV3() * speed * Time.fixedDeltaTime;
        }
        if(Time.time-startTime>moveTime)
        {
            isAdvance = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.GetMask("Ground") || collision.gameObject.tag == "Player")
            isAdvance = false;
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Player>().BeHurt(transform, 1);
        }
        if (collision.gameObject.name == "Hornet")
        {
            gameObject.SetActive(false);

        }
    }
}
