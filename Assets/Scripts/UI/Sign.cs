using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

public class Sign : MonoBehaviour
{
    private const string INTERACTABLE = "Interactable";
    private const string KEYBOARD = "keyboard";
    public GameObject signSprite;
    public Transform playerTrans;
    public bool canPress;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private IInteractable interactable;
    private void Awake()
    {
        animator = signSprite.GetComponent<Animator>();
        spriteRenderer = signSprite.GetComponent<SpriteRenderer>();
        Hide();
    }

    private void OnEnable()
    {
        InputSystem.onActionChange += InputSystem_OnActionChange;
    }

    private void Start()
    {
        GameInput.Instance.OnInteractAction += GameInput_OnInteractAction;
    }

    private void GameInput_OnInteractAction(object sender, EventArgs e)
    {
        if (canPress)
        {
            interactable.TriggerAction();
            SoundManager.Instance.SignPlay();
            canPress = false;
            interactable = null;
        }
    }

    private void InputSystem_OnActionChange(object obj, InputActionChange inputActionChange)
    {
        if (inputActionChange == InputActionChange.ActionStarted)//检测到当前输入钉钉设备了
        {
            var d = ((InputAction)obj).activeControl.device;
            switch (d.device)
            {
                case Keyboard:
                    animator.Play(KEYBOARD);
                    break;
                case DualShockGamepad:
                    break;
            }
        }
    }

    private void Update()
    {
        spriteRenderer.enabled = canPress;
        signSprite.transform.localScale = playerTrans.localScale;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        
        if (other.CompareTag(INTERACTABLE))
        {
            canPress = true;
            interactable = other.GetComponent<IInteractable>();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(INTERACTABLE))
        {
            canPress = false;
        }
    }
    private void Hide()
    {
        spriteRenderer.enabled = false;
    }
}
