using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeChaseState : BaseState
{
    private static readonly int Attack = Animator.StringToHash("attack");
    private Attack attack;
    private Vector3 target;
    private Vector3 moveDir;
    private bool isAttack;
    private float attackRateCounter;
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.chaseSpeed;
        currentEnemy.isRun = true;
        currentEnemy.isWalk = false;
        currentEnemy.wait = false;
        attack = enemy.GetComponent<Attack>();
        currentEnemy.lostTimer = currentEnemy.lostTimerMax;
    }

    public override void LogicUpdate()
    {
        if (currentEnemy.lostTimer <= 0)
        {
            currentEnemy.SwitchState(NPCState.Patrol);
        }

        // 攻击上半身
        target = new Vector3(currentEnemy.attacker.position.x, currentEnemy.attacker.position.y + 1.5f, 0);
        //如果在攻击范围内进行攻击 不在的话就一直移动
        if ((target - currentEnemy.transform.position).magnitude <= attack.attackRange)
        {
            isAttack = true;
            if (!currentEnemy.isHurt)//如果没有受伤就先停下来
            {
                currentEnemy.rb2d.velocity = Vector2.zero;
            }
            //攻击冷却
            attackRateCounter -= Time.deltaTime;
            if (attackRateCounter <= 0)
            {
                currentEnemy.animator.SetTrigger(Attack);
                attackRateCounter = attack.attackRate;
            }
        }
        else
        {
            isAttack = false;
        }

        //移动方向
        moveDir = (target - currentEnemy.transform.position).normalized;
        if (moveDir.x > 0)
        {
            currentEnemy.transform.localScale = new Vector3(
                -1 * Mathf.Abs(currentEnemy.transform.localScale.x),
                currentEnemy.transform.localScale.y,
                currentEnemy.transform.localScale.z
            );
        }
        else if (moveDir.x < 0)
        {
            currentEnemy.transform.localScale = new Vector3(
                Mathf.Abs(currentEnemy.transform.localScale.x),
                currentEnemy.transform.localScale.y,
                currentEnemy.transform.localScale.z
            );
        }
    }

    public override void PhysicsUpdate()
    {
        if (!currentEnemy.isHurt && 
            !currentEnemy.isDead && 
            !currentEnemy.wait &&
            !isAttack)
        {
            currentEnemy.rb2d.velocity = moveDir * (currentEnemy.currentSpeed * Time.fixedDeltaTime);
        }
    }

    public override void OnExit()
    {
        currentEnemy.isRun = false;
    }
}
