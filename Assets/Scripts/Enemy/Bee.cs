using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bee : Enemy
{
    public float patrolRadius;

    protected override void Awake()
    {
        base.Awake();
        patrolState = new BeePatrolState();
        chaseState = new BeeChaseState();
    }

    public override bool FoundPlayer()
    {
        var obj = Physics2D.OverlapCircle(transform.position, checkDistance, attackLayer);
        if (obj)
        {
            attacker = obj.transform;
        }
        return obj;
    }

    public override void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, checkDistance);
        Gizmos.color = Color.green;
        if (spwanPoint == Vector3.zero)
        {
            Gizmos.DrawWireSphere(transform.position, patrolRadius);
        }
        else
        {
            Gizmos.DrawWireSphere(spwanPoint, patrolRadius);
        }
    }

    public override Vector3 GetNewPoint()
    {
        float randomAngle = Random.Range(0f, 2f * Mathf.PI);
        Vector2 randomVector2 = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
        float radius = Random.Range(0.0f, patrolRadius);
        return spwanPoint + (Vector3) (randomVector2 * radius);
    }
    //因为不需要用到父类的移动判断 这里直接重写但空置
    public override void Move()
    {
        
    }
}
