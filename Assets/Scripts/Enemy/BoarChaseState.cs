using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarChaseState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.chaseSpeed;
        currentEnemy.isRun = true;
        currentEnemy.isWalk = false;
    }

    public override void LogicUpdate()
    {
        bool isGround = currentEnemy.physicCheck.isGround && currentEnemy.physicCheck.isLeftGround &&
                        currentEnemy.physicCheck.isRightGround;
        //面向墙的方向撞墙，且在地面并且此时不是等待态
        if (!isGround || (currentEnemy.physicCheck.touchLeftWall && currentEnemy.faceDir.x < 0) 
                       || (currentEnemy.physicCheck.touchRightWall && currentEnemy.faceDir.x > 0))
        {
           currentEnemy.transform.localScale = new Vector3(currentEnemy.faceDir.x, 1, 1);
        }

        if (currentEnemy.lostTimer <= 0)
        {
            currentEnemy.SwitchState(NPCState.Patrol);
        }
    }

    public override void PhysicsUpdate()
    {
    }

    public override void OnExit()
    {
        currentEnemy.lostTimer = currentEnemy.lostTimerMax;
        currentEnemy.isWalk = true;
    }
}
