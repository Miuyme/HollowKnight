using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneDoor : MonoBehaviour
{
    public string NextScene;
    public int checkPointID;
    public int dir;
    public GameObject outPoint;

    private void Awake()
    {
        var pointList = transform.GetComponentInParent<CheckPoints>().points;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            GameManager.Instance.LoadScene(NextScene,true,dir,checkPointID);
    }
}
