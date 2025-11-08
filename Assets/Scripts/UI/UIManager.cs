using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance{get; private set;}
    public PlayerStatusUI playerStatusUI;
    public GameObject mobileTouch;
    public Button settingButton;
    public GameObject pausePanel;
    
    private void OnEnable()
    {
        Character.OnHealthChange += Character_OnHealthChange;
    }
    private void OnDisable()
    {
        Character.OnHealthChange -= Character_OnHealthChange;
    }
    
    private void Awake()
    {
        Instance = this;
        #if UNITY_STANDALONE
            mobileTouch.SetActive(false);
        #endif
        settingButton.onClick.AddListener(TriggerPausePanel);
    }

    private void Start()
    {
        SceneLoader.Instance.OnSceneLoad += SceneLoader_OnSceneLoad;
        SceneLoader.Instance.OnAfterSceneLoad += SceneLoader_OnAfterSceneLoad;
    }

    private void TriggerPausePanel()
    {
        if (pausePanel.activeInHierarchy)
        {
            ContinueGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void ContinueGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
        GameManager.Instance.currentState = GameState.Play;
    }

    private void PauseGame()
    {
        pausePanel.SetActive(true);
        float volume = (SoundManager.Instance.GetMixerVolume() + 80) / 100;
        pausePanel.GetComponent<PausePanelUI>().SetSliderValue(volume);
        Time.timeScale = 0;
        GameManager.Instance.currentState = GameState.Pause;
    }
    private void SceneLoader_OnAfterSceneLoad(GameSceneSO sceneSo)
    {
        bool isMenu = sceneSo.sceneType == SceneType.Menu;
        playerStatusUI.gameObject.SetActive(!isMenu);
    }

    private void SceneLoader_OnSceneLoad(GameSceneSO sceneSo)
    {
        playerStatusUI.gameObject.SetActive(false);//场景加载始终不显示
    }
    private void Character_OnHealthChange(object sender, Character character)
    {
        if (character.characterType == CharacterType.Player)
        {
            float persentage = character.currentHealth/character.maxHealth;
            playerStatusUI.OnHealthChanged(persentage);
            playerStatusUI.OnPowerChange(character);
        }
    }
}
