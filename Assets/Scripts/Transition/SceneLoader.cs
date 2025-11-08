using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour,ISaveable
{
    public static SceneLoader Instance;
    public event Action<GameSceneSO> OnAfterSceneLoad;
    public event Action<GameSceneSO> OnSceneLoad;
    public event EventHandler OnFadeIn;
    public event EventHandler OnFadeOut;
    public Transform playerTrans;
    public Vector3 menuPlayerPos;
    public Vector3 firstPlayerPos;
    public float fadeDuration;
   
    public SceneLoaderEventSO eventSo;
    public GameSceneSO firstLoadSceneSO;
    public GameSceneSO menuLoadSceneSO;
    [SerializeField]private GameSceneSO currentSceneSO;
    private GameSceneSO sceneToLoad;
    private Vector3 positionToGo;
    private bool isFadeScreen;
  
    private bool isLoading;//防止一直切换场景
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameManager.OnNewGameStarted += GameManager_OnNewGameStarted;
        SceneLoaderEventSO_OnLoadRequest(menuLoadSceneSO,menuPlayerPos,false);
        ISaveable saveable = this;
        saveable.RegisterSaveData();
    }
    private void OnDestroy()
    {
        ISaveable saveable = this;
        saveable.UnregisterSaveData();
    }
    /// <summary>
    /// 新游戏按钮逻辑
    /// </summary>
    private void GameManager_OnNewGameStarted(object sender, EventArgs e)
    {
        sceneToLoad = firstLoadSceneSO;
        SceneLoaderEventSO_OnLoadRequest(sceneToLoad,firstPlayerPos,true);
    }
    private void OnEnable()
    {
        eventSo.OnLoadRequest += SceneLoaderEventSO_OnLoadRequest;
  
    }

    private void OnDisable()
    {
        eventSo.OnLoadRequest -= SceneLoaderEventSO_OnLoadRequest;
    }

    

    private void SceneLoaderEventSO_OnLoadRequest(GameSceneSO gameSceneSo, Vector3 pos, bool fadeScene)
    {
        if (!isLoading)
        {
            playerTrans.gameObject.SetActive(false);
            OnSceneLoad?.Invoke(gameSceneSo);
            isLoading = true;
            sceneToLoad = gameSceneSo;
            positionToGo = pos;
            isFadeScreen = fadeScene;
            if (currentSceneSO)
            {
                StartCoroutine(UnloadPreviousScene());
            }
            else
            {
                LoadNewScene();
            }
        }
        
    }

    private IEnumerator UnloadPreviousScene()
    {
        if (isFadeScreen)
        {
            OnFadeIn?.Invoke(this, EventArgs.Empty);
        }
        yield return new WaitForSeconds(fadeDuration);
        //等待异步卸载
        yield return currentSceneSO.sceneReference.UnLoadScene();
        LoadNewScene();
    }
    
    private void LoadNewScene()
    {
        var loadingOption = sceneToLoad.sceneReference.LoadSceneAsync(LoadSceneMode.Additive, true);
        loadingOption.Completed += OnLoadComplete;
    }
    private void OnLoadComplete(AsyncOperationHandle<SceneInstance> obj)
    {
        playerTrans.gameObject.SetActive(true);
        currentSceneSO = sceneToLoad;
        if (isFadeScreen)
        {
            OnFadeOut?.Invoke(this, EventArgs.Empty);
        }
        playerTrans.position = positionToGo;
        isLoading = false;
        if (currentSceneSO.sceneType != SceneType.Menu)
        {
            OnAfterSceneLoad?.Invoke(currentSceneSO);
        }
    }

    public DataDefination GetDataID()
    {
        return GetComponent<DataDefination>();
    }

    public void GetSaveData(Data data)
    {
        data.SaveGameScene(currentSceneSO);
    }

    public void LoadData(Data data)
    {
        //如果有playerID证明运行过 肯定有存储值
        if(data.characterPosDict.ContainsKey(playerTrans.GetComponent<DataDefination>().ID)) 
        {
            positionToGo = data.characterPosDict[playerTrans.GetComponent<DataDefination>().ID].ToVector3();
            SceneLoaderEventSO_OnLoadRequest(data.GetGameScene(), positionToGo, true);
        }
    }
    public void BackToMenu()
    {
        //判断当前是否为主菜单的场景
        if (currentSceneSO == menuLoadSceneSO)
        {
            return;
        }
        SceneLoaderEventSO_OnLoadRequest(menuLoadSceneSO,menuPlayerPos,true);
    }
}
