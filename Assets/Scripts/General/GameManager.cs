using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance{get; private set;}
    public event EventHandler OnGameOver;
    public GameState currentState = GameState.Start;
    public GameState CurrentState
    {
        get => currentState;
        set
        {
            if (currentState != value)
            {
                currentState = value;
                // 触发特定事件
                switch (value)
                {
                    case GameState.GameOver: 
                        OnGameOver?.Invoke(this,EventArgs.Empty);
                        break;
                    case GameState.Start: break;
                    case GameState.Pause: break;
                    case GameState.Play: break;
                }
            }
        }
    }
    public static event EventHandler OnNewGameStarted;
    
    public static void TriggerNewGame()
    {
        OnNewGameStarted?.Invoke(null, EventArgs.Empty);
    }
    private void Awake()
    {
        Instance = this;
    }
    
}
