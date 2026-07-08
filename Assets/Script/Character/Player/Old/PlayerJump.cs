using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump
{
    private PlayerController playerControl;
    private Rigidbody2D rb;
    private PlayerInputControl inputControl;
    private List<JumpUnit> jumpStep;
    private int currentStep;
    private float jumpTimer=0;
    private float wallJumpTimer = 0;
    private MyTrigger pressTrigger;
    private JumpUnit wallRightJump;
    private JumpUnit wallLeftJump;
    private JumpUnit wallJump;

    public PlayerJump(Rigidbody2D rb,PlayerController playerControl)
    {
        this.playerControl = playerControl;
        this.rb = rb;
        inputControl=playerControl.inputControl;
        currentStep = 0;
        jumpStep = new List<JumpUnit>();
        jumpStep.Add(JumpUnit.NULL);
        jumpStep.Add(new JumpUnit(false, 8f, 0.3f, Vector2.up));
        pressTrigger = new MyTrigger(false);

        wallRightJump = new JumpUnit(false, 10f,0.2f,new Vector2(1,1).normalized);
        wallLeftJump = new JumpUnit(false, 10f, 0.2f, new Vector2(-1, 1).normalized);
        wallJump=JumpUnit.NULL;
    }
    public void JumpStart()
    {
        if (!playerControl.isWallSlide)
        {
            Check1or2();
            if (currentStep < jumpStep.Count)
            {
                JumpUnit jump = jumpStep[currentStep];
                if (playerControl.controlState.canJump && pressTrigger.Onenter(inputControl.GamePlay.Jump.IsPressed()))
                {
                    playerControl.controlState.canJump = false;
                    jump.state = true;
                    jumpTimer = 0;
                    playerControl.playerAnim.CallSetTrigger("jumpEnter");
                    playerControl.playerAnim.SetJumpPara(true);
                }
                if (jump.state && pressTrigger.Onexit(inputControl.GamePlay.Jump.IsPressed()))//松手时取消跳跃
                {
                    jump.state = false;
                    ProgressStep();
                }
            }
        }
    }
    public void DoJump()
    {
        //Debug.Log(jumpTimer);
        if (currentStep < jumpStep.Count)
            JumpFunc(jumpStep[currentStep]);
    }
    private void JumpFunc(JumpUnit unit)
    {
        if (!playerControl.isWallSlide)
        {
            if (unit.state)
            {
                if (unit.waitTimer < unit.waitTime)
                    unit.waitTimer += Time.deltaTime;
                else
                {
                    rb.gravityScale = 0;
                    rb.velocity = new Vector2(rb.velocity.x, unit.speed);
                    jumpTimer += Time.deltaTime;
                }
            }
            if ((jumpTimer >= unit.time) && currentStep != 0)
            {
                //Debug.Log("jump over"+ jumpTimer);
                unit.state = false;
                jumpTimer = 0;
                ProgressStep();
            }
        }
    }
    private void Check1or2()
    {
        //Debug.Log("xianzaishi " + currentStep);
        if (jumpStep.Count<3)
            return;
        if(!playerControl.isGrounded&&currentStep==0)
            currentStep=2;
        if(playerControl.isGrounded)
        {
            if(inputControl.GamePlay.Jump.IsPressed())
                currentStep=1;
            else
                currentStep=0;
        }
    }

    private JumpUnit ProgressStep()
    {
        rb.gravityScale = 3;
        playerControl.controlState.canJump = true;
        currentStep++;
        playerControl.playerAnim.CallSetTrigger("jumpExit");
        playerControl.playerAnim.SetJumpPara(false);
        return currentStep < jumpStep.Count? jumpStep[currentStep] : null;
    }

    public void SetStep(int step)
    {
        currentStep = step;
    }
    public void AddJumpUnit(JumpUnit unit)
    {
        jumpStep.Add(unit);
    }
    public void ResetJump()
    {
        currentStep = 0;
    }
    
    public void CheckWallJump(int dir)
    {
        wallJump = dir < 0 ? wallRightJump : wallLeftJump;
        if (playerControl.controlState.canJump && playerControl.isWallSlide&&pressTrigger.Onenter(inputControl.GamePlay.Jump.IsPressed()))
        {
            playerControl.controlState.canJump = false;
            wallJump.state = true;
            wallJumpTimer = 0;
        }
        if (wallJump.state && pressTrigger.Onexit(inputControl.GamePlay.Jump.IsPressed()))//松手时取消跳跃
        {
            wallJump.state = false;
            playerControl.controlState.canJump = true;
        }
    }
    public void DoWallJump()
    {
        if(wallJump.state)
        {
            rb.velocity = wallJump.direction * wallJump.speed;
            wallJumpTimer += Time.deltaTime;
        }
        if ((wallJumpTimer >= wallJump.time))
        {
            //Debug.Log("jump over"+ jumpTimer);
            wallJump.state = false;
            wallJumpTimer = 0;
            playerControl.controlState.canJump = true;
        }
    }
 
}

public class JumpUnit
{
    public bool state;
    public float speed;
    public float time;
    public Vector2 direction;
    public float waitTime;
    public float waitTimer;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="state">是否进入该跳跃阶段</param>
    /// <param name="speed"></param>
    /// <param name="time"></param>
    /// <param name="direction"></param>
    /// <param name="waitTime"></param>
    public JumpUnit( bool state, float speed, float time, Vector2 direction,float waitTime=0)
    {
        this.state = state;
        this.speed = speed;
        this.time = time;
        this.direction = direction;
        this.waitTime = waitTime;
    }
    public static JumpUnit NULL = new JumpUnit(false, 0, 0, Vector2.zero);//地面状态
}