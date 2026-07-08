using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SafeGround : MonoBehaviour
{


    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.TryGetComponent<StateChecker>(out StateChecker checker))
        {
            if(checker.IsGround)
                checker.safeGroundPos = checker.transform.position + Vector3.up * 0.5f;
        }
    }
}
