using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HPBar : MonoBehaviour
{
    [SerializeField]
    private PlayerProperty playerProperty;
    [SerializeField]
    private Player player;
    [SerializeField]
    private Material soulMaterial;
    private float currentMana;
    private int currentHP;
    [SerializeField]
    private float mana;
    private float wave=0.05f;
    [SerializeField]
    private GameObject hpPrefab;
    private GameObject container;
    private List<GameObject> hps;
    private int hpPointer=0;
    private void Awake()
    {
        playerProperty = GameManager.Instance.playerProperty;
        player = GameManager.Instance.player.GetComponent<Player>();
        container = GameObject.Find("HPBar");
        hps = new();
        InitHP();
        HPChange();
        soulMaterial.SetFloat("_mana", -1);
    }

    private void Update()
    {
        if (player.currentMana!=currentMana)
        {
            ManaChange();
        }
        if(player.currentHP!=currentHP)
        {
            HPChange();
        }
    }


    private void InitHP()
    {
        
        for (int i=(int)playerProperty.MaxHealthPoint;i>0;i--)
        {
            GameObject hp = Instantiate(hpPrefab);
            hp.transform.SetParent(container.transform);

            RectTransform rect = hp.GetComponent<RectTransform>();
            rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y, 0f);
            rect.localScale = new Vector3(1, 1, 1);
            hp.SetActive(false);
            hps.Add(hp);
        }
    }
    private void InitHP(int count)
    {
        for (int i = count; i > 0; i--)
        {
            GameObject hp = Instantiate(hpPrefab);
            hp.transform.SetParent(container.transform);

            RectTransform rect = hp.GetComponent<RectTransform>();
            rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y, 0f);
            rect.localScale = new Vector3(1, 1, 1);
            hp.SetActive(false);
            hps.Add(hp);
        }
    }
    private void ManaChange()
    {
        mana = player.currentMana / playerProperty.MaxMana;
        if (player.currentMana == 0)
            mana = -1;
        soulMaterial.SetFloat("_mana", mana);
        currentMana = player.currentMana;
        
    }

    private void HPChange()
    {
        if (player == null)
            player = GameManager.Instance.player.GetComponent<Player>();
        currentHP =(int) MathF.Min(player.currentHP, playerProperty.MaxHealthPoint);

        for (; hpPointer < currentHP;)
        {
            if(hpPointer>=hps.Count)
            {
                InitHP((int)playerProperty.MaxHealthPoint-hps.Count);
            }
            if (hpPointer == -1) hpPointer = 0;
            hps[hpPointer].SetActive(true);
            if (hpPointer + 1 == currentHP)
                return;
            hpPointer++;
        }
        for (; hpPointer+1 > currentHP;)
        {
            Debug.Log(1);
            hps[hpPointer].SetActive(false);
            if (hpPointer + 1 == currentHP)
                break;
            hpPointer = (int)MathF.Max(-1, hpPointer - 1);
        }
        
        Debug.Log(hpPointer);
    }
    
    private IEnumerator WaveEffect()
    {
        wave = 0.2f;
        soulMaterial.SetFloat("_wave",wave);
        yield return new WaitForSeconds(0.15f);
        wave = 0.05f;
        soulMaterial.SetFloat("_wave", wave);
    }
}
