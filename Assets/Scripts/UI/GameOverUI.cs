using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField]private Button restartButton;
    [SerializeField]private Button backToMenuButton;
    [SerializeField] private GameObject mainMenu;
    private void Awake()
    {
        restartButton.onClick.AddListener(() =>
        {
            //TODO:如果没存档过 执行新游戏的逻辑
            if (!DataManager.Instance.SaveFileExists())
            {
                GameManager.TriggerNewGame();
                GameManager.Instance.currentState = GameState.Play;
            }
            else
            {
                Debug.Log("Game Over");
                DataManager.Instance.LoadSceneFromData();
                GameManager.Instance.currentState = GameState.Play;
            }
            Hide();
        });
        backToMenuButton.onClick.AddListener(() =>
        {
            SceneLoader.Instance.BackToMenu();
            Hide();
            mainMenu.SetActive(true);
            //回到主菜单
        });
       
    }

    private void Start()
    {
        GameManager.Instance.OnGameOver += GameManager_OnGameOver;
        Hide();
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnGameOver -= GameManager_OnGameOver;

    }
    private void GameManager_OnGameOver(object sender, EventArgs e)
    {
        Show();
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
}
