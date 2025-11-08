using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public static event EventHandler OnAttack1;
    public static event EventHandler OnAttack2;
    public static event EventHandler OnAttack3;
    private static readonly int VelocityX = Animator.StringToHash("velocityX");
    private static readonly int VelocityY = Animator.StringToHash("velocityY");
    private static readonly int IsGround = Animator.StringToHash("isGround");
    private static readonly int Hurt = Animator.StringToHash("hurt");
    private static readonly int IsDead = Animator.StringToHash("isDead");
    private static readonly int IsCrouch = Animator.StringToHash("isCrouch");
    private static readonly int IsAttack = Animator.StringToHash("isAttack");
    private static readonly int Attack = Animator.StringToHash("attack");
    private static readonly int IsInvulnerable = Animator.StringToHash("isInvulnerable");
    private static readonly int IsOnWall = Animator.StringToHash("isOnWall");
    private static readonly int IsSlide = Animator.StringToHash("isSlide");
    private const float VELOCITY_CHANGE_THRESHOLD = 0.1f;
    //缓存变量
    private Vector2 lastVelocity;
    private bool lastIsGround;
    private bool lastIsCrouch;
    private bool lastHurt;
    private bool lastIsDead;
    private bool lastIsAttack;
    private bool lastIsInvulnerable;
    private bool lastIsOnWall;
    private bool lastIsSlide;
    
    private Animator animator;
    [SerializeField]private PlayerController playerController;
    [SerializeField]private Rigidbody2D rd2d;
    [SerializeField]private PhysicCheck physicCheck;
    [SerializeField]private Character currentCharacter;
    [SerializeField]private GameObject attack1;
    [SerializeField]private GameObject attack2;
    [SerializeField]private GameObject attack3;
    //缓存变量
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentCharacter.OnTakeDamage += Character_OnTakeDamege;
        playerController.OnPlayerAttack += PlayerOnPlayerAttack;
    }

    private void OnEnable()
    {
        //初始化状态
        animator.SetBool(IsGround, physicCheck.isGround);
    }

    private void Character_OnTakeDamege(object sender, Character.OnTakeDamageArgs e)
    {
        animator.SetTrigger(Hurt);
    }
    private void PlayerOnPlayerAttack(object sender, EventArgs e)
    {
        animator.SetTrigger(Attack);
    }
    private void Update()
    {
        UpdateAnimations();
    }
    
    private void UpdateAnimations()
    {
        if (!animator || !playerController || !physicCheck ||!rd2d) 
            return;
        var currentVelocity = rd2d.velocity;
    
        // 使用更精确的比较，避免平方根计算
        if (Mathf.Abs(currentVelocity.x - lastVelocity.x) > VELOCITY_CHANGE_THRESHOLD)
        {
            animator.SetFloat(VelocityX, Mathf.Abs(currentVelocity.x));
            lastVelocity.x = currentVelocity.x;
        }
        if (Mathf.Abs(currentVelocity.y - lastVelocity.y) > VELOCITY_CHANGE_THRESHOLD)
        {
            animator.SetFloat(VelocityY, currentVelocity.y);
            lastVelocity.y = currentVelocity.y;
        }
        UpdateAnimationBoolIfChanged(IsGround, physicCheck.isGround, ref lastIsGround);
        UpdateAnimationBoolIfChanged(IsCrouch, playerController.isCrouch, ref lastIsCrouch);
        UpdateAnimationBoolIfChanged(IsDead, playerController.isDead, ref lastIsDead);
        UpdateAnimationBoolIfChanged(IsInvulnerable, currentCharacter.invulnerable,ref lastIsInvulnerable);
        UpdateAnimationBoolIfChanged(IsOnWall, physicCheck.isOnWall,ref lastIsOnWall);
        UpdateAnimationBoolIfChanged(IsSlide, playerController.isSlide, ref lastIsSlide);
        UpdateAnimationBoolIfChanged(IsAttack, playerController.isAttack, ref lastIsAttack);
    }
    
    private void UpdateAnimationBoolIfChanged(int paramHash, bool newValue, ref bool lastValue)
    {
        if (newValue != lastValue)
        {
            animator.SetBool(paramHash, newValue);
            lastValue = newValue;
        }
    }
    #region 动画帧动作

    private void ShowAttack1()
    {
        OnAttack1?.Invoke(this, EventArgs.Empty);
        attack1.SetActive(true);
    }
    private void HideAttack1()
    {
        attack1.SetActive(false);
    }
    private void ShowAttack2()
    {
        OnAttack2?.Invoke(this, EventArgs.Empty);
        attack2.SetActive(true);
    }
    private void HideAttack2()
    {
        attack2.SetActive(false);
    }
    private void ShowAttack3()
    {
        OnAttack3?.Invoke(this, EventArgs.Empty);
        attack3.SetActive(true);
    }
    private void HideAttack3()
    {
        attack3.SetActive(false);
    }
    #endregion 
   
}
