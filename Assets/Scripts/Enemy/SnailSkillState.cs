using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnailSkillState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = 0;
        currentEnemy.isHide = true;
        currentEnemy.isWalk = false;
        currentEnemy.animator.SetTrigger("skill");
        
        currentEnemy.currentCharacter.invulnerable = true;
        currentEnemy.currentCharacter.invulnerableTimer = currentEnemy.currentCharacter.invulnerableDuration;
    }

    public override void LogicUpdate()
    {
        if (currentEnemy.lostTimer <= 0)
        {
            currentEnemy.SwitchState(NPCState.Patrol);
        }
        currentEnemy.currentCharacter.invulnerableTimer = currentEnemy.currentCharacter.invulnerableDuration;
    }

    public override void PhysicsUpdate()
    {
        
    }

    public override void OnExit()
    {
        currentEnemy.currentCharacter.invulnerable = false;
        currentEnemy.isHide = false;
    }
}
