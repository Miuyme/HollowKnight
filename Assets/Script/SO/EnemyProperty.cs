using System.Collections;
using System.Collections.Generic;
using UnityEngine;




[CreateAssetMenu(fileName = "new Enemy Property", menuName = "SO/Properties/Enemy Property")]
public class EnemyProperty : Property
{
    public float BoxDamage;
    public IdleState idleState;
}
