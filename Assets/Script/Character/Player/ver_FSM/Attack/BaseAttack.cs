using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseAttack : MonoBehaviour
{
    private PlayerProperty property;
    private Player player;
    private void Awake()
    {
        player = GetComponentInParent<Player>();
        property = GetComponentInParent<Player>().property;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        { 
            collision.GetComponent<Enemy>().OnHurt(property.attackDamage);

            player.currentMana += 0.5f;
        }
    }
}
