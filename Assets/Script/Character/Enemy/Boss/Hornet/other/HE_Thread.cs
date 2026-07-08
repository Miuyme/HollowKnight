using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HE_Thread : MonoBehaviour
{
    private SpriteRenderer sprite;


    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        
        //sprite.enabled = false;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        
    }

    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    if (collision.gameObject.name == "Needle")
    //        sprite.enabled = true;
    //    Debug.Log("eeeeee");
    //}
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.name == "Needle" && sprite.enabled)
    //        sprite.enabled = false;
    //}
    public void DisableGameObject()
    {
        gameObject.SetActive(false);
    }
}
