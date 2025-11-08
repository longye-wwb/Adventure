using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Newtonsoft.Json;
using System.IO;
public class DataManager : MonoBehaviour
{
    public static DataManager Instance{ get; private set; }
    public event EventHandler OnSaveDataChanged;
    private List<ISaveable> saveablesList = new List<ISaveable>();
    private static string SCENELOADER = "SceneLoader";
    private static string DATAFILE = "data.sav";
    private Data saveData;
    public bool isLoad;//true为读档加载 false为teleport调用
    private string jsonFolder;
    private void Awake()
    {
        Instance = this;
        saveData = new Data();
        jsonFolder = Application.persistentDataPath + "/SAVEDATA/";
        //C:/Users/longye/AppData/LocalLow/DefaultCompany/Adventure/SAVEDATA/
    }

    private void OnEnable()
    {
        SavePoint.OnSave += OnSave;
    }
    private void OnDisable()
    {
        SavePoint.OnSave -= OnSave;
    }

    private void Start()
    {
        SceneLoader.Instance.OnAfterSceneLoad += SceneLoader_OnAfterSceneLoad;
        GameManager.OnNewGameStarted += GameManager_OnNewGameStarted;
    }
    
    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            LoadSceneFromData();
        }
    }
    void GameManager_OnNewGameStarted(object sender, EventArgs e)
    {
        //新游戏删除存档
        DeleteSaveData();
    }
    //观察者模式/广播模式
    public void RegisterSaveData(ISaveable saveable)
    {
        if (!saveablesList.Contains(saveable))
        {
            saveablesList.Add(saveable);
        }
    }
    public void UnRegisterSaveData(ISaveable saveable)
    {
        saveablesList.Remove(saveable);
    }
    private void OnSave(object sender, EventArgs e)
    {
        Debug.Log("OnSave");
        foreach (var saveable in saveablesList)
        {
            saveable.GetSaveData(saveData);
        }
        var resultPath = jsonFolder + DATAFILE;
        var jsonData = JsonConvert.SerializeObject(saveData);

        if (!Directory.Exists(jsonFolder))
        {
            Directory.CreateDirectory(jsonFolder);
        }
        File.WriteAllText(resultPath, jsonData);
        OnSaveDataChanged?.Invoke(this,EventArgs.Empty);
    }
    private void SceneLoader_OnAfterSceneLoad(GameSceneSO obj)
    {
        LoadData();
    }
    public void LoadSceneFromData()
    {
        if (!SaveFileExists())
        {
            return;
        }
        //先loadScene 再加载数据
        foreach (var saveable in saveablesList)
        {
            if (saveable.GetType().Name == SCENELOADER)
            {
                saveable.LoadData(saveData);
                //恢复游戏状态
                GameManager.Instance.currentState = GameState.Play;
            }
        }
    }
    public void LoadData()
    {
        //先loadScene 再加载数据
        foreach (var saveable in saveablesList)
        {
            if (saveable.GetType().Name == SCENELOADER)
            {
                continue;
            }
            saveable.LoadData(saveData);
        }
    }
    public void ReadSavedData()
    {
        var resultPath = jsonFolder + DATAFILE;
        if (File.Exists(resultPath))
        {
            var stringData = File.ReadAllText(resultPath);
            var jsonData = JsonConvert.DeserializeObject<Data>(stringData);
            saveData = jsonData;
        }
    }
    // 删除存档方法
    private void DeleteSaveData()
    {
        string savePath = Path.Combine(Application.persistentDataPath, jsonFolder, DATAFILE);
        
        try
        {
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
                Debug.Log("存档删除成功: " + savePath);
                OnSaveDataChanged?.Invoke(this,EventArgs.Empty);
            }
            else
            {
                Debug.Log("没有找到存档文件");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("删除存档失败: " + e.Message);
        }
    }
    public bool SaveFileExists()
    {
        string savePath = Path.Combine(Application.persistentDataPath, jsonFolder, DATAFILE);
        return File.Exists(savePath);
    }
}
