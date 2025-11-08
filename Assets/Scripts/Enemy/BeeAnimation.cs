using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeAnimation : MonoBehaviour
{
    private static readonly int IsWalk = Animator.StringToHash("isWalk");
    private static readonly int Hurt = Animator.StringToHash("hurt");
    private static readonly int IsDead = Animator.StringToHash("isDead");
    [SerializeField] private Bee bee;
    private Animator animator;
    [SerializeField]private Character currentCharacter;
    [SerializeField]private GameObject attackPoint;
    //缓存
    private bool lastIsWalk;
    private bool lastIsDead;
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
        UpdateAnimationBoolIfChanged(IsWalk, bee.isWalk,ref lastIsWalk);
        UpdateAnimationBoolIfChanged(IsDead, bee.isDead,ref lastIsDead);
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
        bee.DestroyAfterAnimation();
    }
    private void ShowAttack()
    {
        attackPoint.SetActive(true);
    }
    private void HideAttack()
    {
        attackPoint.SetActive(false);
    }
}
