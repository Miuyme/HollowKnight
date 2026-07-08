using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaskPanel : MonoBehaviour
{
    public float fadeTime;
    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
        GameManager.Instance.OnStartSwitchScene += FadeIn;
        GameManager.Instance.OnEndSwitchScene += FadeOut;
    }
    private void FadeIn()
    {
        StartCoroutine(FadeInCoro());
    }

    private void FadeOut()
    {
        StartCoroutine(FadeOutCoro());
    }
    IEnumerator FadeInCoro()
    {
        float alpha = 0;
        image.color=new Color(0,0,0,0);
        while (true)
        {
            alpha += 1 / fadeTime*Time.fixedDeltaTime;
            
            image.color = new Color(0, 0, 0, alpha);
            if (alpha >= 1)
                break;
            yield return new WaitForFixedUpdate();
        }
    }

    IEnumerator FadeOutCoro()
    {
        float alpha = 1;
        image.color = new Color(0, 0, 0, 1);
        while (true)
        {
            alpha -= 1 / fadeTime * Time.fixedDeltaTime;

            image.color = new Color(0, 0, 0, alpha);
            if (alpha <=0)
                break;
            yield return new WaitForFixedUpdate();
        }
    }
}
