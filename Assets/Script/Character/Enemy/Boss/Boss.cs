using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : Enemy
{
    public int phase;

    public Dictionary<string, IState> skills;


    
    public IState GetSkill(string skillName)
    {
        return skills[skillName];
    }
}
