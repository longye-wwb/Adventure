using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarAnimation : MonoBehaviour
{
    private static readonly int IsWalk = Animator.StringToHash("isWalk");
    private static readonly int Hurt = Animator.StringToHash("hurt");
    private static readonly int IsDead = Animator.StringToHash("isDead");
    private static readonly int IsRun = Animator.StringToHash("isRun");
    [SerializeField] private Boar boar;
    private Animator animator;
    [SerializeField]private Character currentCharacter;
    //缓存
    private bool lastIsWalk;
    private bool lastIsDead;
    private bool lastIsRun;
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
       UpdateAnimationBoolIfChanged(IsWalk, boar.isWalk,ref lastIsWalk);
       UpdateAnimationBoolIfChanged(IsDead, boar.isDead,ref lastIsDead);
       UpdateAnimationBoolIfChanged(IsRun, boar.isRun,ref lastIsRun);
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
        boar.DestroyAfterAnimation();
    }
}
