using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnailPatrolState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.normalSpeed;
        currentEnemy.isWalk = true;
    }

    public override void LogicUpdate()
    {
        if (currentEnemy.FoundPlayer() && !currentEnemy.isHurt)
        {
            currentEnemy.SwitchState(NPCState.Skill);
        }

        bool isGround = currentEnemy.faceDir.x == -1
            ? currentEnemy.physicCheck.isLeftGround
            : currentEnemy.physicCheck.isRightGround;
        bool isLeftOnWall = currentEnemy.physicCheck.touchLeftWall && currentEnemy.faceDir.x < 0;
        bool isRightOnWall = currentEnemy.physicCheck.touchRightWall && currentEnemy.faceDir.x > 0;
        if (!isGround || isLeftOnWall || isRightOnWall)
        {
            currentEnemy.wait = true;
            currentEnemy.isWalk = false;
            currentEnemy.rb2d.velocity = Vector2.zero;
        }
    }

    public override void PhysicsUpdate()
    {
        
    }

    public override void OnExit()
    {
        currentEnemy.isWalk = false;
    }
}
