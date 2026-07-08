using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerStateMachine : StateMachine 
{
    private Player player;

    public StateChecker stateChecker;
    public bool canRotate = true;
    public bool compulsoryRotate = false;

    public int JumpCount = 1;
    public int dashCount = 1;
    public MyTimer dashTimer;


    private MyTimer attackSpeedTimer;
    private AttackDir dir;
    private MyTimer attackStateTimer;
    private bool attackState;
    private int attackNum=1;

    public bool isDown;
    override protected void Awake()
    {
        base.Awake();
        player = GetComponent<Player>();
        chara = player;
        states.Add("idle", new IdlePlayer(this));
        states.Add("walk", new WalkPlayer(player.moveSpeed,this));
        states.Add("jump1",new JumpPlayer(player.jumpSpeed,player.jumpTime,-1,player.moveSpeed,this));
        states.Add("jump2",new JumpPlayer(player.jumpSpeed+4,player.twiceJumpTime,0.08f, player.moveSpeed,this));
        states.Add("fall",new FallPlayer(player.downSpeed, player.moveSpeed,this));
        states.Add("dash", new DashPlayer(player.dashSpeed, player.dashTime,this));
        states.Add("wallSlide",new WallSlidePlayer(player.wallSlideSpeed,this));
        states.Add("wallJump",new WallJumpPlayer(player.wallJumpSpeed ,0.15f,this));
        states.Add("wallJump2", new WallJump2Player(player.wallJumpSpeed,this));
        states.Add("downSlash", new DownSlash(this));
        states.Add("onHit", new OnHitPlayer(this));
        //states.Add("recoil", new RecoilPlayer(this));
        //states.Add("sit", new SitPlayer(this));
        Init("idle");

        dashTimer = new MyTimer(player.dashCD);
        attackSpeedTimer = new MyTimer(player.property.attackSpeed);
        attackStateTimer = new MyTimer(0.5f);
    }

    protected override void Update()
    {
        
        base.Update();
        DashCDOnGround();
        Rotate();
        Attack();
        Heal();
    }
    public JumpPlayer CallJump()
    {
        switch(JumpCount)
        {
            case 1:
                return states["jump1"] as JumpPlayer;
                
            case 2:
                return states["jump2"] as JumpPlayer;
            default:
                return null;
        }

    }
    public void RefreshJump(int jump)
    {
        switch(jump)
        {
            case 1:
                JumpCount = 1;
                break;
            case 2:
                JumpCount = 2;
                break;
        }
    }
    public void RefreshDash()
    {
        dashCount = 1;
    }
    /// <summary>
    /// 设置蹬墙跳折返持续时间
    /// </summary>
    /// <param name="time"></param>
    public void EnterWallJump2WithTime(float time)
    {
        if (states["wallJump2"]==null)
        {
            Debug.Log("none State");
            return;
        }
        WallJump2Player wj2 = states["wallJump2"] as WallJump2Player;
        wj2.SetTime(time);
        SwitchState(wj2);
    }
    private void DashCDOnGround()
    {
        if(dashCount<=0&&dashTimer.Do()&&stateChecker.IsGround)
        {
            dashCount = 1;
            dashTimer.Reset();
        }
    }
    private void Attack()
    {
        if (player.controlState.canAttack&&stateChecker.InputAttack)
        {
            DoAttack();
            attackState = true;
            attackStateTimer.Reset();
        }
        if(attackSpeedTimer.Do())
        {
            player.controlState.canAttack = true;
        }
        if(attackStateTimer.Do())
        {
            attackState = false;
            attackNum = 1;
        }
        if(attackState && stateChecker.InputAttack)
        {
            attackNum =attackNum == 1 ? 2 : 1;
        }
    }
    
    private void DoAttack()
    {
        player.controlState.canAttack = false;
        attackSpeedTimer.Reset();
        if (stateChecker.InputY < 0&&!stateChecker.IsGround)
            dir = AttackDir.Down;
        else if (stateChecker.InputY > 0)
            dir = AttackDir.Up;
        else
            dir = AttackDir.Face;

        switch(dir)
        {
            case AttackDir.Up:
                chara.animator.SetTrigger("attackUp");
                break;
            case AttackDir.Face:
                if(attackNum==1)
                    chara.animator.SetTrigger("attack1");
                if(attackNum==2)
                    chara.animator.SetTrigger("attack2");
                break;
            case AttackDir.Down:
                chara.animator.SetTrigger("attackDown");
                break;
        }
    }

    #region 旋转
    private void Rotate()
    {
        if (canRotate)
        {
            if (compulsoryRotate)
            {
                transform.rotation = Quaternion.Euler(0, 90 + stateChecker.faceDir * 90, 0);
            }
            else
                transform.rotation = Quaternion.Euler(0, 90 + stateChecker.faceWantDir * 90, 0);
            if (compulsoryRotate && stateChecker.InputX != 0)
                compulsoryRotate = false;
        }

    }
    public void Rotate(int dir)
    {
        compulsoryRotate = true;
        transform.rotation = Quaternion.Euler(0, 90 + dir * 90, 0);
    }
    #endregion

   //heal
    private void Heal()
    {
        if(stateChecker.Heal&& player.currentMana>=3)
        {

            player.currentHP =Mathf.Min(player.property.MaxHealthPoint,player.currentHP+1);
            player.currentMana=Mathf.Max(0, player.currentMana-3);
        }
    }

    private class SitPlayer : PlayerStates
    {
        public SitPlayer(StateMachine SM) : base(SM) { }

        public override void Enter(Chara chara)
        {
            
        }
        public override void UpDate(Chara chara)
        {
            chara.rb.velocity = Vector2.zero;
            if(PSM.stateChecker.InputX!=0||PSM.stateChecker.InputY!=0)
            {
                PSM.SwitchState("idle");
            }
        }
    }
}

