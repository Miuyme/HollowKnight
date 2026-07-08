using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneFollow : MonoBehaviour
{
    public ObjLayerUnit[] objLayers=new ObjLayerUnit[6];
    private Vector3 lastCameraPos;
    private bool canPara=true;
    private void Start()
    {
        lastCameraPos = GameManager.Instance.player.transform.position;
        RefreshLayers();
        GameManager.Instance.OnStartSwitchScene += () => SetCanPara(false);
        GameManager.Instance.OnEndSwitchScene += () => lastCameraPos = GameManager.Instance.player.transform.position;
        GameManager.Instance.OnEndSwitchScene += () => RefreshLayers();
        GameManager.Instance.OnEndSwitchScene += () => SetCanPara(true);
        
    }

    private void OnEnable()
    {
        RefreshLayers();
    }
    private void LateUpdate()
    {
        if (canPara)
            ParallaxScene();
    }
    public void ParallaxScene()
    {
        Vector3 moveDis = transform.position - lastCameraPos;
        foreach (var unit in objLayers)
        {
            unit.layerObj.transform.position += new Vector3(moveDis.x * unit.speedRate, 0, 0);
        }
        lastCameraPos = transform.position;
    }
    public void RefreshLayers()
    {
        objLayers[0].layerObj = GameObject.Find("BG_back3");
        objLayers[1].layerObj = GameObject.Find("BG_back2");
        objLayers[2].layerObj = GameObject.Find("BG_back1");
        objLayers[3].layerObj = GameObject.Find("BG_front1");
        objLayers[4].layerObj = GameObject.Find("BG_front2");
        objLayers[5].layerObj = GameObject.Find("BG_front3");
        
    }
    
    public void SetCanPara(bool value)
    {
        canPara = value;
    }

}


[Serializable]
public struct ObjLayerUnit
{
    public GameObject layerObj;
    public float speedRate;
}
