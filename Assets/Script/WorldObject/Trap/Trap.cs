using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    public TrapType type;
    public float damage;


    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.BeHurt(transform, damage);
            if(type==TrapType.Default)
                if (collision.transform.TryGetComponent<StateChecker>(out StateChecker checker))
                {
                    player.transform.position = checker.safeGroundPos;
                }
        }
        
    }
}
