using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D), typeof(PhysicCheck))]
public class Enemy : MonoBehaviour
{
    [HideInInspector]public Rigidbody2D rb2d;
    [HideInInspector]public PhysicCheck physicCheck;
    [HideInInspector]public Character currentCharacter;
    [HideInInspector]public Animator animator;
    private BaseState currentState;
    protected BaseState chaseState;
    protected BaseState patrolState;
    protected BaseState skillState;
    [Header("基本参数")]
    [SerializeField]public float normalSpeed;
    [SerializeField]public float chaseSpeed;
    [SerializeField]public float currentSpeed;
    [SerializeField]private float hurtForce;
    public Vector3 faceDir{get; private set;}
    public bool isWalk;
    public bool isRun;
    public bool wait;
    public bool isHurt{get; private set;}
    public bool isDead{get; private set;}
    public bool isHide;
    public Transform attacker;
    public Vector3 spwanPoint;
    [Header("计时器")]
    [SerializeField]private float waitTimer;
    [HideInInspector]public float lostTimer;
    [SerializeField]private float waitTimerMax;
    public float lostTimerMax;
    [Header("检测")] 
    public Vector2 centerOffset;
    public Vector2 checkSize;
    public float checkDistance;
    public LayerMask attackLayer;
    protected virtual void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        physicCheck = GetComponent<PhysicCheck>();
        currentCharacter = GetComponent<Character>();
        animator = GetComponentInChildren<Animator>();
        currentSpeed = normalSpeed;
        waitTimer = waitTimerMax;
        lostTimer = lostTimerMax;
        spwanPoint = transform.position;
    }

    private void OnEnable()
    {
        currentState = patrolState;
        currentState.OnEnter(this);
    }

    private void Start()
    {
        currentCharacter.OnTakeDamage += Character_OnTakeDamage;
        currentCharacter.OnDead += Character_OnDead;
        //每次出生后注册进去 这样所有敌人都会被注册一次 而Load是在这个之后执行的所以不影响
        var dataDefination = GetComponent<DataDefination>();
        if (dataDefination)
        {
            EnemyManager.Instance.UpdateEnemyDict(dataDefination.ID,this);
        }
    }
    private void Update()
    {
        faceDir = new Vector3(-transform.localScale.x, 0, 0);//由于素材原因 面向左的时候X为1 所以这里反过来获取
        currentState.LogicUpdate();
        WaitTimer();
        //DrawBoxCastDebug();
    }

    private void FixedUpdate()
    {
        if (!isHurt && !isDead && !wait)
        {
            Move();
        }
        currentState.PhysicsUpdate();
    }

    private void OnDisable()
    {
        currentState.OnExit();
    }
    public virtual void Move()
    {
        rb2d.velocity = new Vector2(faceDir.x * currentSpeed * Time.fixedDeltaTime, rb2d.velocity.y);
    }
    /// <summary>
    /// 计时器
    /// </summary>
    private void WaitTimer()
    {
        //如果全是false 证明在空中
        if (wait)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
            {
                wait = false;
                isWalk = true;
                waitTimer = waitTimerMax;
                transform.localScale = new Vector3(faceDir.x, 1, 1);
            }
        }

        if (!FoundPlayer() && lostTimer > 0)
        {
            lostTimer -= Time.deltaTime;
        }
        else
        {
            lostTimer = lostTimerMax;
        }
    }

    public virtual bool FoundPlayer()
    {
        return Physics2D.BoxCast(transform.position + (Vector3)centerOffset, checkSize, 
            0, faceDir, checkDistance, attackLayer);
    }
    private void DrawBoxCastDebug()
    {
        Vector2 origin = (Vector2)transform.position + centerOffset;
        Vector2 end = origin + (Vector2)faceDir * checkDistance;
        Vector2 halfSize = checkSize * 0.5f;
    
        // 计算Box的四个角点
        Vector2 perpendicular = new Vector2(-faceDir.y, faceDir.x).normalized * halfSize.y;
        Vector2 parallel = faceDir.normalized * halfSize.x;
    
        Vector2[] corners = new Vector2[4]
        {
            origin - parallel + perpendicular, // 左上
            origin + parallel + perpendicular, // 右上
            origin + parallel - perpendicular, // 右下
            origin - parallel - perpendicular  // 左下
        };
    
        // 绘制BoxCast区域
        Color debugColor = FoundPlayer() ? Color.red : Color.green;
    
        for (int i = 0; i < 4; i++)
        {
            Vector2 startCorner = corners[i];
            Vector2 endCorner = startCorner + (Vector2)faceDir * checkDistance;
        
            // 绘制边线
            Debug.DrawLine(startCorner, endCorner, debugColor);
        
            // 绘制起点和终点的连接线
            Debug.DrawLine(startCorner, corners[(i + 1) % 4], debugColor);
            Debug.DrawLine(endCorner, corners[(i + 1) % 4] + (Vector2)faceDir * checkDistance, debugColor);
        }
    }
    public void SwitchState(NPCState npcState)
    {
        var newState = npcState switch
        {
            NPCState.Chase => chaseState,
            NPCState.Patrol => patrolState,
            NPCState.Skill => skillState,
            _ =>null
        };
        currentState.OnExit();
        currentState = newState;
        currentState?.OnEnter(this);
    }
    public virtual Vector3 GetNewPoint()
    {
        return transform.position;
    }
    #region 事件相关
    private void Character_OnTakeDamage(object sender, Character.OnTakeDamageArgs e)
    {
        attacker = e.transform;
        if (attacker.position.x - transform.position.x > 0)//攻击者在右边
        {
            transform.localScale = new Vector3(-1, 1, 1);//面向攻击者
        }

        if (attacker.position.x - transform.position.x < 0)//攻击者在左边
        {
            transform.localScale = new Vector3(1, 1, 1);//面向攻击者
        }
        isHurt = true;
        Vector2 dir = new Vector2(attacker.position.x - transform.position.x , 0).normalized;
        rb2d.velocity = new Vector2(0,rb2d.velocity.y);//停止现有的位移
        StartCoroutine(Hurt(dir));
    }

    IEnumerator Hurt(Vector2 dir)
    {
        rb2d.AddForce(-dir * hurtForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.45f);//等待动画结束 
        isHurt = false;//恢复移动
    }
    private void Character_OnDead(object sender, EventArgs e)
    {
        isDead = true;
        gameObject.layer = 2;//设置为ignore层
        //更新状态
        EnemyManager.Instance.UpdateEnemyDict(GetComponent<DataDefination>().ID,this, false);
    }

    public void DestroyAfterAnimation()
    {
        Destroy(gameObject);
    }
    #endregion

    public virtual void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position + (Vector3)centerOffset+new Vector3(checkDistance*-transform.localScale.x,0,0), 0.2f);
    }
}
