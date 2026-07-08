using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public SaveData[] saves = new SaveData[4]; 
    public int activeSave=-1;
    public SaveData activeSaveData;
    public float time2Save;//游戏保存时间计时起点
    public GameObject playerPrefab;
    public GameObject player;
    public bool canSave = false;
    public string saveBenchScene;
    public Area saveArea;
    public int canSaveBenchId=0;
    public int checkPointID=0;//上次存档的记录点ID
    public PlayerProperty playerProperty;
    private GameObject[] Cameras;
    public GameObject checkPoint;
    private Scene currentScene;

    public event Action OnStartSwitchScene;
    public event Action OnEndSwitchScene;

    public event Action OnPlayerInit;
    protected override void Awake()
    {
        base.Awake();
        player = Instantiate(playerPrefab,Vector3.zero,new Quaternion());
        player.SetActive(false);
        OnPlayerInit?.Invoke();
        playerProperty = player.GetComponent<Player>().property;
        time2Save = Time.time;
        if (!PlayerPrefs.HasKey("savePath"))
            PlayerPrefs.SetString("savePath", Application.persistentDataPath + "/Save/");
        LoadAllSaves();

        //关闭同场景下摄像机
        Cameras = GameObject.FindGameObjectsWithTag("Camera");
        if (Cameras.Length == 0)
            Debug.Log("empty");
        foreach (var obj in Cameras)
        {
            obj.SetActive(false);
        }
    }

    private void Start()
    {
        LoadScene("StartScene");
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Respawn();
        }
        //if(Input.GetKeyDown(KeyCode.Alpha2))
        //{
        //    Instance.LoadScene("StartScene");
        //}
    }


    #region 存档
    public void SaveGame()
    {
        activeSaveData.time += (Time.time - time2Save);
        time2Save = Time.time;
        activeSaveData.lastScene = saveBenchScene;
        activeSaveData.checkPointID = checkPointID;
        activeSaveData.saveArea = saveArea;
        activeSaveData.playerData.maxHealthPoint = playerProperty.MaxHealthPoint;
        activeSaveData.playerData.maxMana = playerProperty.MaxMana;
        activeSaveData.playerData.attackDamage = playerProperty.attackDamage;
        activeSaveData.playerData.attackSpeed = playerProperty.attackSpeed;
        activeSaveData.playerData.fireBallDamage = playerProperty.fireBallDamage;
        activeSaveData.playerData.screamDamage = playerProperty.screamDamage;
        activeSaveData.playerData.diveDamage = playerProperty.diveDamage;
        WriteData();
    }

    public void BenchSave()
    {
        saveBenchScene = checkPoint.scene.name;
        checkPointID = canSaveBenchId;
        saveArea = checkPoint.GetComponent<CheckPoints>().area;
        MyLog.LogStart();
        Debug.Log("saveScene: " + saveBenchScene);
        Debug.Log("saveBenchID: " + checkPointID);
        MyLog.LogEnd();
        SaveGame();
        player.GetComponent<Player>().currentHP = playerProperty.MaxHealthPoint;
    }
    //public void SaveGame(int checkPointID)
    //{
    //    activeSaveData.time += Time.time - time2Save;
    //    activeSaveData.lastScene = saveBenchScene;
    //    activeSaveData.checkPointID = checkPointID;
    //    activeSaveData.playerData.maxHealthPoint = playerProperty.MaxHealthPoint;
    //    activeSaveData.playerData.maxMana = playerProperty.MaxMana;
    //    activeSaveData.playerData.attackDamage = playerProperty.attackDamage;
    //    activeSaveData.playerData.attackSpeed = playerProperty.attackSpeed;
    //    activeSaveData.playerData.fireBallDamage = playerProperty.fireBallDamage;
    //    activeSaveData.playerData.screamDamage = playerProperty.screamDamage;
    //    activeSaveData.playerData.diveDamage = playerProperty.diveDamage;
    //    WriteData();
    //}

    private void WriteData()
    {
        Debug.Log("save");
        string saveFile = JsonUtility.ToJson(activeSaveData);
        string Path = PlayerPrefs.GetString("savePath");
        if (!Directory.Exists(Path))
        {
            Directory.CreateDirectory(Path);
        }
        string saveFilePath = Path+"save" + (activeSave + 1) + ".json";
        File.WriteAllText(saveFilePath,saveFile);
        PlayerPrefs.Save();
        Debug.Log(saveFilePath);
    }
    public void WriteData(SaveData save,int index)
    {
        Debug.Log("save");
        string saveFile = JsonUtility.ToJson(save);
        string Path = PlayerPrefs.GetString("savePath");
        if (!Directory.Exists(Path))
        {
            Directory.CreateDirectory(Path);
        }
        string saveFilePath = Path + "save" + (index + 1) + ".json";
        File.WriteAllText(saveFilePath, saveFile);
        Debug.Log(saveFilePath);
    }

    public void LoadAllSaves()
    {
        Debug.Log("Load");
        for (int i=0;i<4;i++)
        {
            string filePath = PlayerPrefs.GetString("savePath") + "save" + (i + 1) + ".json";
            Debug.Log(filePath);
            if (!File.Exists(filePath))
            {
                saves[i] = null;
                continue;
            }
            string json = File.ReadAllText(filePath);

            SaveData save = JsonUtility.FromJson<SaveData>(json);
            if(save==null)
            {
                saves[i] = null;
                continue;
            }
            saves[i] = save;

        }
    }

    public void DeleteSave(int index)
    {
        string path = PlayerPrefs.GetString("savePath") + "save" + (index + 1) + ".json";
        
        saves[index] = null;
        if (File.Exists(path))
            File.Delete(path);

    }

    public SaveData CreateNewGame()
    {
        return SaveData.newSave;
    }
    #endregion


    #region 加载场景
    public void LoadSceneFromSave(int index)
    {
        StartCoroutine(LoadSceneAndUI(index));
        
    }
    private IEnumerator LoadSceneAndUI(int index)
    {
        OnStartSwitchScene?.Invoke();
        var save= Instance.saves[index];
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(save.lastScene,LoadSceneMode.Additive);
        yield return asyncLoad;
        AsyncOperation UILoad = SceneManager.LoadSceneAsync(2,LoadSceneMode.Additive);//
        yield return UILoad;
        //卸载原场景
        SceneManager.UnloadSceneAsync(1);
        saveBenchScene = save.lastScene;
        checkPointID = save.checkPointID;
        checkPoint= GameObject.FindGameObjectWithTag("CheckPoint");
        currentScene = checkPoint.scene;
        foreach (var obj in Cameras)
        {
            obj.SetActive(true);
        }
        //加载数据
        
        LoadPlayerProperty(index);
        LoadGameSettings();
        Respawn();
     
        OnEndSwitchScene?.Invoke();
    }
    public void LoadScene(string sceneName, bool isDoor,int dir, int index=0)
    {
        StartCoroutine(LoadAsyncScene(sceneName,isDoor,dir,index));

        
    }
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadAsyncScene(sceneName));
    }
    private IEnumerator LoadAsyncScene(string sceneName, bool isDoor, int dir, int index)
    {
        OnStartSwitchScene?.Invoke();
        // 开始加载
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        while (!asyncLoad.isDone)
        {
            Debug.Log($"加载进度: {asyncLoad.progress}");
            yield return null;
        }
        AsyncOperation asyncUnload= SceneManager.UnloadSceneAsync(currentScene);
        yield return asyncUnload;
        checkPoint = GameObject.FindGameObjectWithTag("CheckPoint");
        currentScene = checkPoint.scene;
        Debug.Log("check:" + GameObject.FindGameObjectWithTag("CheckPoint").GetComponent<CheckPoints>().points[index]);

        if (isDoor)
            Instance.player.transform.position = checkPoint.GetComponent<CheckPoints>().points[index].GetComponent<SceneDoor>().outPoint.transform.position;
        else
            Instance.player.transform.position = checkPoint.GetComponent<CheckPoints>().points[index].transform.position+Vector3.up*0.5f;
        player.transform.rotation = Quaternion.Euler(0, 90 + 90 * dir, 0);
        OnEndSwitchScene?.Invoke();
    }
    IEnumerator LoadAsyncScene(string sceneName)
    {
        OnStartSwitchScene?.Invoke();
        // 开始加载
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName,LoadSceneMode.Additive);

        while (!asyncLoad.isDone)
        {
            Debug.Log($"加载进度: {asyncLoad.progress}");
            yield return null;
        }
        if(activeSave!=-1)
            SceneManager.UnloadSceneAsync(currentScene);
        OnEndSwitchScene?.Invoke();
    }


    public void LoadPlayer(int index)
    {
        //Instantiate(Player);
        LoadPlayerProperty(index);
    }

    public static void BackToMenu()
    {
        Instance.SaveGame();
        Instance.LoadScene("StartScene");
        Scene ui= SceneManager.GetSceneByName("UIScene");
        SceneManager.UnloadSceneAsync(ui);
        foreach(var c in Instance.Cameras)
        {
            c.SetActive(false);
        }
        Instance.player.SetActive(false);
    }

    #endregion

    #region 数据
    public void LoadPlayerProperty(int index)
    {
        SaveData save = saves[index];
        Debug.Log("loadProperty");
        playerProperty.attackDamage = save.playerData.attackDamage;
        playerProperty.attackSpeed = save.playerData.attackSpeed;
        playerProperty.MaxHealthPoint = save.playerData.maxHealthPoint;
        playerProperty.MaxMana = save.playerData.maxMana;
        player.GetComponent<Player>().currentHP = save.playerData.maxHealthPoint;
        player.GetComponent<Player>().currentMana = 0;
        Debug.Log("loadProperty complete");
        //SaveData save = saves[0];
        //playerProperty.attackDamage = 1;
        //playerProperty.attackSpeed = 0;
        //playerProperty.MaxHealthPoint = 5;
        //playerProperty.MaxMana = 9;
        //player.GetComponent<Player>().currentHP = 5;
        //player.GetComponent<Player>().currentMana = 0;

    }

    public void LoadGameSettings()
    {
        Debug.Log("loadAudio");
        AudioManager.Instance.LoadAllAudioConfig();
        Debug.Log("loadAudio complete");
    }
    public PlayerProperty GetPlayerProperty()
    {
        return playerProperty;
    }
    #endregion

    public void Respawn()
    {
        Debug.Log("PlayerRespawn");
        if (saveBenchScene != currentScene.name)
            LoadScene(saveBenchScene,false,-1,checkPointID);
        else
        {
            player.transform.position = checkPoint.GetComponent<CheckPoints>().points[checkPointID].transform.position+Vector3.up*0.5f;
        }
        if (checkPoint == null)
        {
            Debug.LogError("没有找到 CheckPoint 标签的对象！");
            return;
        }
        
        
        MyLog.LogStart();
        Debug.Log("cpPos " + checkPoint.transform.position);
        Debug.Log("playerPos " + player.transform.position);
        MyLog.LogEnd();
        Transform attackObj= player.transform.GetChild(0).GetChild(1);
        for(int i=0;i<3;i++)
        {
            attackObj.GetChild(i).gameObject.SetActive(false);
        }
        player.SetActive(true);
        player.GetComponent<PlayerStateMachine>().SwitchState("idle");
        Debug.Log("PlayerRespawn complete");
    }
    public void EXITGAME()
    {
        Debug.Log("quit");
        Application.Quit();
    }
}
