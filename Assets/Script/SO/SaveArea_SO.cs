using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="AreaPicture",menuName ="SO/AreaPicture")]
public class SaveArea_SO : ScriptableObject
{
    [Serializable]
    public struct AreaUnit
    {
        public Area area;
        public Sprite sprite;
    }

    public List<AreaUnit> areas;
}
