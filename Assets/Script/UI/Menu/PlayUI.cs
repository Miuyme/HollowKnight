using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayUI : Canvas_
{
    public PlayerProperty playerProperty;
    private bool isPause = false;


    protected override void Awake()
    {
        base.Awake();
        playerProperty = GameManager.Instance.playerProperty;
    }
    
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SwitchPausePanel();
            Debug.Log("pause");
        }
        PlayerInputControl input= GameManager.Instance.player.GetComponent<StateChecker>().input;
        if (isPause)
            input.GamePlay.Disable();
        else
            input.GamePlay.Enable();
    }

    

    public void SwitchPausePanel()
    {
        if(!isPause)
        {
            SwitchPanels(2);
            isPause = true;
            Time.timeScale = 0;
            return;
        }
        if(isPause)
        {
            SwitchPanels(0);
            isPause = false;
            Time.timeScale = 1;
        }
    }

    public void BackToMenu()
    {
        GameManager.BackToMenu();
    }
}
