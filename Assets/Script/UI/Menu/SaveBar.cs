using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaveBar : MonoBehaviour
{
    public int index;
    public GameObject clearButton;
    public GameObject nullState;
    public GameObject existsState;
    public bool isNull;
    public TMP_Text timeText;
    public TMP_Text areaText;
    [Header("BackGround")]
    public SaveArea_SO areaBG;
    public GameObject backGround;
    [Header("Hp")]
    public GameObject hps;
    public GameObject hpPrefab;

    private void Awake()
    {
        clearButton.SetActive(false);
        
        Debug.Log(transform.GetChild(0).GetChild(3).GetChild(2).name);
        timeText = transform.GetChild(0).GetChild(3).GetChild(2).GetComponent<TMP_Text>();
        areaText = transform.GetChild(0).GetChild(3).GetChild(1).GetComponent<TMP_Text>();
        nullState.SetActive(false);
        existsState.SetActive(false);
    }
    
    public void RefreshUI()
    {
        float time=GameManager.Instance.saves[index].time;
        float hours = time / 3600;
        float mins = time / 60;
        if(timeText!=null)
            timeText.SetText($"{(int)hours}H {(int)mins}M");
        if (areaText != null)
            areaText.SetText(Dictionaries.Area2String(GameManager.Instance.saves[index].saveArea));
        if(backGround!=null)
        {
            Area area = GameManager.Instance.saves[index].saveArea;
            foreach(var a in areaBG.areas)
            {
                if(a.area==area)
                {
                    backGround.GetComponent<Image>().sprite = a.sprite;
                }
            }
        }
        InitHP();
    }

    public void SetNull()
    {
        clearButton.SetActive(false);
        existsState.SetActive(false);
        nullState.SetActive(true);
        isNull = true;
    }

    public void SetExists()
    {
        nullState.SetActive(false);
        clearButton.SetActive(true);
        existsState.SetActive(true);
        isNull = false;
    }

    private void InitHP()
    {
        for (int i = (int)GameManager.Instance.saves[index].playerData.maxHealthPoint; i > 0; i--)
        {
            GameObject hp = Instantiate(hpPrefab);
            hp.transform.SetParent(hps.transform);

            RectTransform rect = hp.GetComponent<RectTransform>();
            rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y, 0f);
            rect.localScale = new Vector3(0.9f,0.9f, 1);
            hp.SetActive(true);
        }
    }

    public void DeleteThisSave()
    {
        GameManager.Instance.DeleteSave(index);
        SetNull();
    }
    public void StartButton()
    {
        if(isNull)
        {
            SaveData newSave = GameManager.Instance.CreateNewGame();
            GameManager.Instance.saves[index] = newSave;
            GameManager.Instance.WriteData(newSave, index);
            isNull = false;
        }
        LoadGameFromSave();
        GameManager.Instance.activeSave = index;
        GameManager.Instance.activeSaveData = GameManager.Instance.saves[index];
        Time.timeScale = 1;
    }
    private void LoadGameFromSave()
    {
        GameManager.Instance.LoadSceneFromSave(index);
       
    }
    
}
