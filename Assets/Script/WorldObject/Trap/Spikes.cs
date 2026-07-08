using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spikes : Trap
{
    public bool canAttack;
    public float waitTime;
    private float timer;
    private int state=0;
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        timer = Time.time;
    }
    private void Update()
    {
        if(canAttack && Time.time - timer > waitTime)
        {
            timer = Time.time;
            if(state==0)
            {
                animator.SetTrigger("attack");
                state = 1;
            }
            else
            {
                animator.SetTrigger("back");
                state = 0;
            }
        }
    }


}
