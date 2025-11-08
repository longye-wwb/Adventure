using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField]private Button newGameButton;
    [SerializeField]private Button continueButton;
    [SerializeField]private Button exitButton;
    private void Awake()
    {
        newGameButton.onClick.AddListener(() =>
        {
            GameManager.TriggerNewGame();
            GameManager.Instance.currentState = GameState.Play;
            Hide();
        });
        continueButton.onClick.AddListener(() =>
        {
            DataManager.Instance.ReadSavedData();//读取数据
            DataManager.Instance.LoadSceneFromData();
            GameManager.Instance.currentState = GameState.Play;
            Hide();
        });
        exitButton.onClick.AddListener(() => { Application.Quit();});
    }

    private void Start()
    {
        DataManager.Instance.OnSaveDataChanged += DataManager_OnSaveDataChanged;
        continueButton.interactable = DataManager.Instance.SaveFileExists();
    }
    
    void DataManager_OnSaveDataChanged(object sender, EventArgs e)
    {   
        continueButton.interactable = DataManager.Instance.SaveFileExists();
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
    public void Show()
    {
        gameObject.SetActive(true);
    }
}
