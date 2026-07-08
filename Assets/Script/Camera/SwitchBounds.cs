using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchBounds : MonoBehaviour
{
    private CinemachineVirtualCamera v_camera;

    private void Awake()
    {
        v_camera = GetComponent<CinemachineVirtualCamera>();
        v_camera.Follow = GameManager.Instance.player.transform;
    }

    private void Start()
    {
        SwitchBoundWithTag();
        GameManager.Instance.OnEndSwitchScene += SwitchBoundWithTag;
    }
    public void SwitchBoundWithTag()
    {
        PolygonCollider2D collider2D = GameObject.FindGameObjectWithTag("Bounds").GetComponent<PolygonCollider2D>();
        CinemachineConfiner confiner = GetComponent<CinemachineConfiner>();
        confiner.m_BoundingShape2D = collider2D;
        //confiner2D.InvalidateCache();
    }
}
