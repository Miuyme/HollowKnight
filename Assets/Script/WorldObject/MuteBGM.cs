using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MuteBGM : MonoBehaviour
{
    private void Start()
    {
        gameObject.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag=="Player")
            GameObject.Find("BGM").GetComponent<BGMPlayer>().canPlay = false;
        gameObject.SetActive(false);
    }
}
