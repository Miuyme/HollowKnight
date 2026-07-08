using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bench : MonoBehaviour
{
    public int index=0;

    private void Awake()
    {
        var pointList= transform.GetComponentInParent<CheckPoints>().points;
        for(int i=0;i<pointList.Count;i++)
        {
            if (pointList[i] == gameObject)
                index = i;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("EEETTT");
            GameManager.Instance.canSave = true;
            GameManager.Instance.canSaveBenchId = index;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            if(collision.GetComponent<StateChecker>().Interaction)
                GameManager.Instance.BenchSave();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("EEEXXX");
            GameManager.Instance.canSave = false;
        }
    }
   
}
