using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dictionaries
{
    private static Dictionary<Area, string> Areas = new() { {Area.GreenPath,"GreenPath" },{ Area.DirtMouth,"DirtMouth"} , { Area.WhitePalace, "WhitePalace" } };

    public static string Area2String(Area area)
    {
        return Areas[area];
    }
}
