using System;
using UnityEngine;
public enum AttackDir
{
    Up,
    Face,
    Down
}
/// <summary>
/// 敌人待机时的默认方式
/// </summary>
public enum IdleState
{
    patrol,
    stand
}

public enum ClipName
{
    In, Click
}

[Serializable]
public enum Area
{
    GreenPath,DirtMouth,WhitePalace
}

public enum SwitchStateMode
{
    Normal,Additive
}

public enum TrapType
{
    Default,CantAttack, Saw ,Spike
}