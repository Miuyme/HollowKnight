using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void LandHandler();
public class StateChecker : MonoBehaviour
{
    public PlayerInputControl input;
    [SerializeField] private Transform groundChecker;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private Transform wallChecker;
    [SerializeField] private float wallCheckRadius;
    [SerializeField] private float inputBufferTime;
    public bool IsGround { get; private set; }
    public bool IsWall { get; private set; }
    public bool CanClimb { get; private set; }

    //起始朝向
    public float startFace = -1;
    /// <summary>
    /// 角色面朝方向
    /// </summary>
    public float faceDir { get; private set; }
    /// <summary>
    /// x轴上输入，决定是否转向
    /// </summary>
    public int faceWantDir { get; private set; }
    /// <summary>
    /// x轴上输入，决定是否移动
    /// </summary>
    public float InputX { get; private set; }
    public float InputY { get; private set; }
    public bool InputDash { get; private set; }
    public bool InputJump { get; private set; }
    public bool EnterJump { get; private set; }
    public bool ExitJump { get; private set; }
    public bool InputAttack { get; private set; }
    
    public bool Interaction { get; private set; }

    public bool Heal { get; private set; }
    //public bool Interaction=false;

    private MyTrigger dashTrigger;
    private MyTrigger jumpTrigger;

    private InputBuffer DashBuffer;


    public Vector3 safeGroundPos;
    public event Action OnInstanceAwake;
    private void Awake()
    {
        input = new PlayerInputControl();
        faceWantDir = -1;
        dashTrigger = new MyTrigger(false);
        jumpTrigger = new MyTrigger(false);
        DashBuffer = new(inputBufferTime);
        OnInstanceAwake?.Invoke();
    }

    private void OnEnable()
    {
        input.Enable();
        
    }
    private void Update()
    {
        IsGround= Physics2D.OverlapCircle(groundChecker.position, groundCheckRadius, LayerMask.GetMask("Ground"));//地面监测
        //if (groundCheckTrigger.Onenter(IsGround))
        //    Land?.Invoke();
        //if (groundCheckTrigger.Onexit(IsGround))
        //    EnterFall?.Invoke();
       
        IsWall= Physics2D.OverlapCircle(wallChecker.position, wallCheckRadius, LayerMask.GetMask("Ground"));//墙壁监测
        CanClimb = IsWall && !IsGround;
        InputX = input.GamePlay.Move.ReadValue<Vector2>().x;
        InputY = input.GamePlay.Move.ReadValue<Vector2>().y;
        InputJump = input.GamePlay.Jump.IsPressed();
        InputDash = DashBuffer.Check(dashTrigger.Onenter(input.GamePlay.Dash.IsPressed()));
        EnterJump = jumpTrigger.Onenter(InputJump);
        ExitJump = jumpTrigger.Onexit(InputJump);
        InputAttack = input.GamePlay.Attack.WasPressedThisFrame();
        Heal = input.GamePlay.Spell.WasPressedThisFrame();
        Interaction = !Interaction && InputY > 0 ? true : false;
        faceDir = transform.forward.z > 0 ? -1 : 1;
        if (InputX != 0)
            faceWantDir = InputX > 0 ? 1 : -1;
    }
    private void OnDisable()
    {
        input.Disable();
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundChecker.position, groundCheckRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(wallChecker.position, wallCheckRadius);
    }

    public PlayerInputControl GetInput()
    {
        return input;
    }
    

}

public class InputBuffer
{
    private float time;
    private float bufferTime;

    public InputBuffer(float bt)
    {
        bufferTime = bt;
    }
    public bool Check(bool value)
    {
        if (value)
            time = Time.time;
        if (Time.time - time > bufferTime)
            return false;
        return true;
    }
}
