using System.Collections;
using System.Collections.Generic;
using UnityEngine;




[CreateAssetMenu(fileName = "Player Property", menuName = "SO/Properties/Player Property")]
public class PlayerProperty : Property
{
    public float MaxMana;
    
    public float attackSpeed;
    public float attackDamage;
    public float fireBallDamage;
    public float screamDamage;
    public float diveDamage;
}
