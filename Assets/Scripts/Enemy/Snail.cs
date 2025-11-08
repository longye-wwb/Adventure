using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snail : Enemy
{
    private const string SNAIL_PREMOVE = "preMove";
    private const string SNAIL_RECOVER = "recover";
    protected override void Awake()
    {
        base.Awake();
        patrolState = new SnailPatrolState();
        skillState = new SnailSkillState();
    }

    public override void Move()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName(SNAIL_PREMOVE)
            || animator.GetCurrentAnimatorStateInfo(0).IsName(SNAIL_RECOVER))
        {
            return;
        }
        base.Move();
    }
}
