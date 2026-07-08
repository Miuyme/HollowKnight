using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Chara
{
    public EnemyProperty property;
    public event Action OnDie;
    private bool alive;
    public ParticleSystem particle;
    private void OnEnable()
    {
        currentHP = property.MaxHealthPoint;
        alive = true;
        OnDie += () => Debug.Log("ddddd");
    }
    private void Update()
    {
        if(alive&&currentHP<=0)
        {
            alive = !alive;
            OnDie?.Invoke();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Player>().BeHurt(transform, property.Damage);
        }
    }
    
    /// <summary>
    /// 获取面对玩家的方向
    /// </summary>
    /// <returns></returns>
    public Vector2 GetPlayerDir()
    {
        float dir = GameManager.Instance.player.transform.position.x - transform.position.x;
        return dir > 0 ? Vector2.right : Vector2.left;
    }
    public Vector3 GetPlayerDir3()
    {
        return (GameManager.Instance.player.transform.position - transform.position).normalized;
    }
    public void OnHurt(float damage)
    {
        MyLog.LogPrint("dead", "");
        StartCoroutine(OnHit(damage));
        
    }

    IEnumerator OnHit(float damage)
    {
        particle.Play();
        currentHP -= damage;
        rb.velocity = -GetPlayerDir3() * 6f;
        yield return new WaitForSeconds(0.2f);
        rb.velocity = Vector3.zero;
    }
}
