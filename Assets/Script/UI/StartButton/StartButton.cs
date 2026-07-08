using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class StartButton : MonoBehaviour,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler
{
    
    private GameObject pointer_left;
    private GameObject pointer_right;
    private Animator animator;
    private Canvas_ canvas;
    
    private void Awake()
    {
        pointer_left = transform.GetChild(1).GetChild(0).gameObject;
        pointer_right = transform.GetChild(1).GetChild(1).gameObject;
        canvas = GetComponentInParent<Canvas_>();
        animator = transform.GetChild(1).GetComponent<Animator>();
        
        pointer_left.SetActive(false);
        pointer_right.SetActive(false);
    }
   

    public void OnPointerClick(PointerEventData eventData)
    {
        canvas.PlayAudio(ClipName.Click);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StopCoroutine(PointerExit());
        pointer_left.SetActive(true);
        pointer_right.SetActive(true);
        animator.SetTrigger("In");
        canvas.PlayAudio(ClipName.In);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        animator.SetTrigger("Out");
        StartCoroutine(PointerExit());
    }

    private IEnumerator PointerExit()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        pointer_left.SetActive(false);
        pointer_right.SetActive(false);
    }

    
    
}
