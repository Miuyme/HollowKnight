using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class MyExtension 
{
    public static Vector3 V2ToV3(this Vector2 v2,float z=0)
    {
        return new Vector3(v2.x, v2.y, z);
    }

}

public static class MyLog
{
    public static void LogStart()
    {
        Debug.Log("start-------------------------");
    }
    public static void LogEnd()
    {
        Debug.Log("end-------------------------");
    }
    public static void LogPrint( string title, object message)
    {
        Debug.Log(title + "-------------------------");
        Debug.Log(message);
        Debug.Log("end-------------------------");
    }
}