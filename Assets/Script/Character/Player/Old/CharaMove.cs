using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaMove
{
    private Vector2 velocity;
    //private float acceleration;
    private Rigidbody2D rb;

    public CharaMove(Rigidbody2D rb)
    {
        this.rb = rb;
    }

    public void SetVelocity(Vector2 velocity)
    {
        this.velocity = velocity;
        //acceleration = velocity.x==0?(velocity.x - rb.velocity.x)/ 0.1f: (velocity.x - rb.velocity.x) / 0.5f;
    }

    public void Move(ControlState controlState)
    {
        if (controlState.canMove)
        {
            //if ((Mathf.Abs(velocity.x) - Mathf.Abs(rb.velocity.x)) > 0 | velocity.x==0)
            //{
            //    rb.AddForce(new Vector2(acceleration, 0), ForceMode2D.Force);
            //}
            //else
                rb.velocity = new Vector2(velocity.x, rb.velocity.y);
        }
    }

    public void Stop()
    {
        SetVelocity(Vector2.zero);
    }

}
