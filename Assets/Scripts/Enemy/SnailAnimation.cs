using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnailAnimation : MonoBehaviour
{
    private static readonly int IsWalk = Animator.StringToHash("isWalk");
    private static readonly int Hurt = Animator.StringToHash("hurt");
    private static readonly int IsDead = Animator.StringToHash("isDead");
    private static readonly int IsHide = Animator.StringToHash("isHide");
    [SerializeField] private Snail snail;
    private Animator animator;
    [SerializeField]private Character currentCharacter;
    //缓存
    private bool lastIsWalk;
    private bool lastIsDead;
    private bool lastIsHide;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        currentCharacter.OnTakeDamage += Character_OnTakeDamage;
    }
    private void Character_OnTakeDamage(object sender, Character.OnTakeDamageArgs e)
    {
        animator.SetTrigger(Hurt);
    }
    private void Update()
    {
        SetAnimation();
    }

    private void SetAnimation()
    {
        UpdateAnimationBoolIfChanged(IsWalk, snail.isWalk,ref lastIsWalk);
        UpdateAnimationBoolIfChanged(IsDead, snail.isDead,ref lastIsDead);
        UpdateAnimationBoolIfChanged(IsHide, snail.isHide,ref lastIsHide);
    }
    private void UpdateAnimationBoolIfChanged(int paramHash, bool newValue, ref bool lastValue)
    {
        if (newValue != lastValue)
        {
            animator.SetBool(paramHash, newValue);
            lastValue = newValue;
        }
    }
    private void DestroyAfterAnimation()
    {
        snail.DestroyAfterAnimation();
    }
}
