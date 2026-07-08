using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine :MonoBehaviour
{
    protected IState currentState;
    public IState CurrentState { get => currentState; }
    public Dictionary<string, IState> states;
    
    public Chara chara;

    public delegate void OnStateChange();

    public OnStateChange stateChange;
    public bool Pause = false;
    
    protected virtual void Awake()
    {
        states = new Dictionary<string, IState>();
    }
    
    protected virtual void Update()
    {
        if(!Pause)
            currentState.UpDate(chara);
    }

    public virtual void SwitchState(string stateName)
    {
        Debug.Log("switch tO:"+stateName+"name:"+gameObject.name);
        IState newState = states[stateName];
        if (newState == null)
            return;
        currentState.Exit(chara);
        newState.Enter(chara);
        currentState = newState;
    }
    public virtual void SwitchState(IState newState)
    {
        if (newState == null)
            return;
        currentState.Exit(chara);
        newState.Enter(chara);
        currentState = newState;
        stateChange?.Invoke();
    }
    public void Init(string startState)
    {
        Pause = false;
        currentState = states[startState];
        if(currentState==null)
        {
            Debug.Log("初始化失败，起始错误");
            return;
        }
        
    }
    public string GetCurrentState()
    {
        if (states.Count > 0)
        {
            foreach (var e in states)
            {
                if (e.Value == currentState)
                    return e.Key;
            }
        }
        return null;
    }
    
    public void MoveX(float speed,int dir)
    {
        chara.rb.velocity = new Vector2(speed * dir, chara.rb.velocity.y);
    }
    public void MoveX(float speed, float dir)
    {
        if (dir > 0)
            dir = 1;
        if (dir < 0)
            dir = -1;
        chara.rb.velocity = new Vector2(speed * dir, chara.rb.velocity.y);
    }
    public void MoveY(float speed, int dir)
    {
        chara.rb.velocity = new Vector2(chara.rb.velocity.x, speed * dir);
    }
    public void SetStop(bool pause)
    {
        Pause = pause;
    }
    public void Exit()
    {
        currentState.Exit(chara);
        Pause = true;
        currentState = null;
    }
}
