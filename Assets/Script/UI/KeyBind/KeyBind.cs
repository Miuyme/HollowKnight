using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class KeyBind : MonoBehaviour
{
    public string behaviour;//要绑定的行为
    

    public InputActionReference actionReference;

    public int bindIndex;

    public TMP_Text bindText;
    public TMP_Text behaviourText;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;//重绑定操作监听

    private void Awake()
    {
        RefreshBindText();
        behaviourText.text = behaviour;
        GameManager.Instance.player.GetComponent<StateChecker>().OnInstanceAwake += LoadBind;
    }
    public void GetKeyBind()
    {
        if (rebindingOperation != null)
            return;

        var action = actionReference.action;
        action.Disable();//禁用该行为防止误操作

        rebindingOperation = action.PerformInteractiveRebinding(bindIndex).WithCancelingThrough("<keyboard>/escape")
            .OnCancel(operation =>
            {
                action.Enable();
                operation.Dispose();
                rebindingOperation = null;
            }).OnComplete(operation =>
            {
                //Debug.Log(action.bindings[bindIndex].effectivePath);
                //Debug.Log(action.GetBindingDisplayString(bindIndex));
                action.Enable();
                RefreshBindText();
                SaveKeyBind();
                operation.Dispose();
                rebindingOperation = null;
            });
        rebindingOperation.Start();
    }

    private void RefreshBindText()
    {
        bindText.text = actionReference.action.GetBindingDisplayString(bindIndex);
    }

    private void SaveKeyBind()
    {
        string json = actionReference.action.actionMap.asset.SaveBindingOverridesAsJson();
        
        PlayerPrefs.SetString("keyBind",json);
        PlayerPrefs.Save();
        GameManager.Instance.player.GetComponent<StateChecker>().input.asset.LoadBindingOverridesFromJson(json);
    }
    private void LoadBind()
    {
        if (!PlayerPrefs.HasKey("keyBind"))
            return;

        string json = PlayerPrefs.GetString("keyBind");
        
        GameManager.Instance.player.GetComponent<StateChecker>().input.asset.LoadBindingOverridesFromJson(json);
        Debug.Log("loadedBind");
    }
}
