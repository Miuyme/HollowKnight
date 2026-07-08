using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraEffect : MonoBehaviour
{
    public float freezeTime;
    private void Start()
    {
        GameManager.Instance.player.GetComponent<Player>().OnHit += (t)=>{ Freeze(freezeTime); };
    }
    public void Freeze(float time)
    {
        StopAllCoroutines();
        StartCoroutine(FreezeCoro(time));
    }

    IEnumerator FreezeCoro(float time)
    {
        Time.timeScale = 0.1f;
        yield return new WaitForSecondsRealtime(time);
        Time.timeScale = 1;
    }
}
