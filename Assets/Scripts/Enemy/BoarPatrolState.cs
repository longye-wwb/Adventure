using UnityEngine;

public class BoarPatrolState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.normalSpeed;
        currentEnemy.isWalk = true;
        currentEnemy.isRun = false;
    }

    public override void LogicUpdate()
    {
        if (currentEnemy.FoundPlayer() && !currentEnemy.isHurt)
        {
            currentEnemy.SwitchState(NPCState.Chase);
        }
        bool isGround = currentEnemy.faceDir.x == -1
            ? currentEnemy.physicCheck.isLeftGround
            : currentEnemy.physicCheck.isRightGround;
        //面向墙的方向撞墙，且在地面并且此时不是等待态
        if ((!isGround || (currentEnemy.physicCheck.touchLeftWall && currentEnemy.faceDir.x < 0) 
                      || (currentEnemy.physicCheck.touchRightWall && currentEnemy.faceDir.x > 0)) 
            && !currentEnemy.wait)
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
