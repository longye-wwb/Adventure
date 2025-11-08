using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance{get; private set;}
    private PlayerInput playerInput;
    public event EventHandler OnJumpAction;
    public event EventHandler OnAttackAction;
    public event EventHandler OnSlideAction;
    public event EventHandler OnInteractAction;
    private void Awake()
    {
        Instance = this;
        playerInput = new PlayerInput();
        playerInput.Enable();
        playerInput.GamePlay.Jump.started += Jump_Started;
        playerInput.GamePlay.Attack.started += Attack_Started;
        playerInput.GamePlay.Slide.started += Slide_Started;
        playerInput.GamePlay.Confirm.started += Confirm_Started;

    }

    private void Confirm_Started(InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    private void Slide_Started(InputAction.CallbackContext obj)
    {
        OnSlideAction?.Invoke(this, EventArgs.Empty);
    }

    private void Attack_Started(InputAction.CallbackContext obj)
    {
        OnAttackAction?.Invoke(this, EventArgs.Empty);
    }

    private void Jump_Started(InputAction.CallbackContext obj)
    { 
        OnJumpAction?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMoveDirection()
    {
        Vector2 inputVector = playerInput.GamePlay.Move.ReadValue<Vector2>();
        return inputVector;
    }

    public void StopPlayerInput()
    {
        playerInput.GamePlay.Disable();
    }
    public void StartPlayerInput()
    {
        playerInput.GamePlay.Enable();
    }
    public PlayerInput GetPlayerInput()
    {
        return playerInput;
    }
}
