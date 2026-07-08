using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerInputControl inputControl;
    public Rigidbody2D rb;

    private CharaMove charaMove;
    private PlayerJump playerJump;
    public ControlState controlState;
    private ControlState dashState;
    public float speed;
    private int faceDirection=-1;
    private int lastFaceDir = 0;
    [Header("跳跃参数")]
    public float jumpSpeed;
    public float jumpTime;
    [SerializeField] private Transform groundChecker;
    [SerializeField] private float checkRadius;
    [Header("冲刺参数")]
    public int dashCount = 1;
    public float dashSpeed;
    public float dashTime;
    public bool isGrounded=true;
    private float dashCD;
    private MyTimer dashTimer;
    private MyTrigger dashTrigger;
    private int dashDir = 0;
    [Header("墙壁相关")]
    public Transform wallChecker;
    public float wallCheckRadius;
    [SerializeField] private bool onWall=false;
    public float wallSlideSpeed;
    public LayerMask wallLayer;
    private MyTrigger wallSlideTrigger;//进入状态
    public bool isWallSlide=false;
    [Header("动画")]
    public PlayerAnim playerAnim;
    public bool ignoreAnim=true;
    private void Awake()
    {
        inputControl = new PlayerInputControl();
        
    }
    
    private void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        charaMove = new CharaMove(rb);
        controlState = ControlState.origin;
        dashState = ControlState.stun;
        //
        dashCD = dashTime+0.2f;//初始化冲刺冷却时间
        dashTimer = new MyTimer(dashCD);
        dashTimer.Cplt();
        dashTrigger = new MyTrigger(false);
        //
        playerJump = new PlayerJump(rb, this);
        playerJump.AddJumpUnit(new JumpUnit(false, 8f, 0.2f, Vector2.up,0.1f));//加入二段跳
        //
        wallLayer = LayerMask.GetMask("Ground");
        wallSlideTrigger = new MyTrigger(false);
        //
        playerAnim = new PlayerAnim(this);
        lastFaceDir = faceDirection;
    }

    private void OnEnable()
    {
        inputControl.Enable();
    }

    private void Update()
    {
        PhysicCheck();
        MoveCheck();
        playerJump.JumpStart();
        Rotate(faceDirection); 
        WallSlideCheck();
        playerJump.CheckWallJump(faceDirection);
        Dash();

        playerAnim.SetWalkPara();
        if (Input.GetKeyDown(KeyCode.F))
            StartCoroutine(TestCoroutine());
    }

    private void FixedUpdate()
    {
        charaMove.Move(controlState);
        WallSlide();
        playerJump.DoWallJump();
        playerJump.DoJump();

    }

    private void OnDisable()
    {
        inputControl.Disable();
    }
    private void PhysicCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundChecker.position, checkRadius, LayerMask.GetMask("Ground"));//地面监测
        onWall = onWall = Physics2D.OverlapCircle(wallChecker.position, wallCheckRadius, wallLayer);//墙壁监测
    }
    private void MoveCheck()
    {
        if (inputControl.GamePlay.Move.ReadValue<Vector2>().x != 0 &&controlState.canMove)
        {
            Vector2 v = new Vector2(inputControl.GamePlay.Move.ReadValue<Vector2>().x * speed, rb.velocity.y);
            faceDirection = inputControl.GamePlay.Move.ReadValue<Vector2>().x > 0? 1 : -1;
            if (faceDirection != lastFaceDir)
            { 
                playerAnim.CallSetTrigger("needRotate");
                ignoreAnim = isGrounded ? false : true;
            }
            lastFaceDir = faceDirection;
            charaMove.SetVelocity(v);
        }
        else
        {
            charaMove.Stop();
        }
    }
#region 冲刺相关
    public void Dash()
    {
        if (dashTimer.Do()&&dashTrigger.Onenter (inputControl.GamePlay.Dash.IsPressed()) && dashCount > 0)
        {
            StartCoroutine(DashCoroutine(dashTime));
            playerAnim.CallSetTrigger("dash");
            dashTimer.Reset(); 
        }
        if(isGrounded)
            dashCount = 1;
    }
    IEnumerator DashCoroutine(float time)
    {
        Debug.Log("dash");
        dashCount--;
        controlState = dashState;
        float vx = dashDir * dashSpeed;
        faceDirection=dashDir;
        rb.gravityScale = 0;
        rb.velocity = new Vector2(vx, 0);
        yield return new WaitForSeconds(time);
        rb.velocity = Vector2.zero;
        controlState=ControlState.origin;
        rb.gravityScale = 3;
    }
    IEnumerator TestCoroutine()
    {
        while (true)
        {
            Debug.Log(rb.velocity.y);
            yield return new WaitForSeconds(1f);
        }
    }
#endregion
    private void Rotate(int dir)
    {
        if(ignoreAnim)
            transform.rotation = Quaternion.Euler(0, 90+dir * 90, 0);
    }
    private void WallSlideCheck()
    {
        if (onWall && !isGrounded)
        {
            isWallSlide = true;
            rb.gravityScale = 0;
            dashDir =-faceDirection;
        }
        else
        {
            isWallSlide = false;
            //rb.gravityScale = isGrounded?0:3;
            dashDir = faceDirection;
        }
    }
    private void WallSlide()
    {
        if(isWallSlide)
        {
            rb.velocity = new Vector2(rb.velocity.x, -wallSlideSpeed);
        }
    }

    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundChecker.position, checkRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(wallChecker.position, wallCheckRadius);
    }
    
}
