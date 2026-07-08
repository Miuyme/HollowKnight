using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hornet : Boss
{
    
    protected override void Awake()
    {
        base.Awake();
        skills = new();
        skills.Add("idle", new H_idle(this));
        skills.Add("run", new H_Run(this));
        skills.Add("dash", new H_Dash(this));
        skills.Add("throw", new H_Throw(this));
        skills.Add("jump", new H_Jump(this));
        skills.Add("dead", new H_Dead(this));
        currentHP = property.MaxHealthPoint;
        
    }
       
}
