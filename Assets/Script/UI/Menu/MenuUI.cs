using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuUI : Canvas_
{
    [SerializeField]
    private GameObject[] saveBars=new GameObject[4];
    private bool isInitSave = false;

    protected override void Awake()
    {
        base.Awake();
        
    }

    private void Start()
    {
        Time.timeScale = 1;
    }
    private void Update()
    {
        if (!isInitSave && activePanel == panels[2])
        {
            InitSavePanel();
            isInitSave = true;
        }
    }
    public void InitSavePanel()
    {
        for(int i=0;i<4;i++)
        {
            SaveBar saveBar = saveBars[i].GetComponent<SaveBar>();
            if (GameManager.Instance.saves[i]==null)
            {
                saveBar.SetNull();
                saveBar.isNull = true;
            }
            else
            {
                saveBar.SetExists();
                saveBar.isNull = false;
                saveBar.RefreshUI();
            }
        }
    }
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("exit game");
    }

    

}
