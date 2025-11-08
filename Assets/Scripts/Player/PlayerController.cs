using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController LocalInstance{get; private set;}
    public event EventHandler OnPlayerAttack;
    [SerializeField]private Vector2 inputDirection;
    [SerializeField]private float speed;
    [SerializeField]private float Jumpforce;
    [SerializeField]private float wallJumpForce;
    [SerializeField]private float wallSlideSpeed;
    [SerializeField]private float slideDistance;
    [SerializeField]private float slideSpeed;
    private CapsuleCollider2D coll;
    private Vector2 originalOffset;
    private Vector2 originalSize;
    private PhysicCheck physicCheck;
    private Rigidbody2D rb2d;
    private Character currentCharacter;
    [Header("物理材质")] 
    [SerializeField] private PhysicsMaterial2D normal; 
    [SerializeField] private PhysicsMaterial2D wall; 
    [Header("状态")]
    public bool isAttack;
    public bool isHurt;
    public bool isCrouch {get; private set;}
    public bool isDead{get; private set;}
    public bool isSlide {get; private set;}
    public bool wallJump {get; private set;}
    
    [SerializeField]private float hurtForce;
    public int slidePowerCost;
    private void Awake()
    {
        LocalInstance = this;
        physicCheck = GetComponent<PhysicCheck>();
        rb2d = GetComponent<Rigidbody2D>();
        currentCharacter = GetComponent<Character>();
        coll = GetComponent<CapsuleCollider2D>();
        originalOffset = coll.offset;
        originalSize = coll.size;
    }

    private void Start()
    {
        GameInput.Instance.OnJumpAction += GameInput_OnJumpAction;
        GameInput.Instance.OnAttackAction += GameInput_OnAttackAction;
        GameInput.Instance.OnSlideAction += GameInput_OnSlideAction;
        SceneLoader.Instance.OnAfterSceneLoad += SceneLoader_OnAfterSceneLoad;
        SceneLoader.Instance.OnSceneLoad += SceneLoader_OnSceneLoad;
        currentCharacter.OnTakeDamage += Character_OnTakeDamage;
        currentCharacter.OnDead+= Character_OnDead;
    }

    private void SceneLoader_OnSceneLoad(GameSceneSO obj)
    {
        GameInput.Instance.StopPlayerInput();

    }
    private void SceneLoader_OnAfterSceneLoad(GameSceneSO obj)
    {
        GameInput.Instance.StartPlayerInput();
        isDead = false;
    }

    private void Update()
    {
        inputDirection = GameInput.Instance.GetMoveDirection();
        CheckState();
    }

    private void FixedUpdate()
    {
        if (!isHurt && !isAttack)
        {
            MoveMent();
        }
    }

    private void MoveMent()
    {
        //线性速度
        if (!isCrouch && !wallJump)//蹲着不能走 没那个动画
        {
            rb2d.velocity = new Vector2(inputDirection.x * Time.deltaTime * speed , rb2d.velocity.y);
        }
        int faceDir = (int)transform.localScale.x;
       
        if (inputDirection.x > 0)
        {
            faceDir = 1;
        }
        if (inputDirection.x < 0)
        {
            faceDir = -1;

        }

        isCrouch = inputDirection.y < -0.5 && physicCheck.isGround;
        if (isCrouch)
        {
            coll.size = new Vector2(originalSize.x, originalSize.y - 0.3f);
            coll.offset = new Vector2(originalOffset.x, originalOffset.y - 0.15f);
        }
        else
        {
            coll.size = originalSize;
            coll.offset = originalOffset;
        }
        transform.localScale = new Vector3(faceDir, transform.localScale.y, transform.localScale.z);
    }
    
    private void GameInput_OnJumpAction(object sender, EventArgs e)
    {
        if (physicCheck.isGround)
        {
            rb2d.AddForce(transform.up * Jumpforce, ForceMode2D.Impulse);//加入瞬时力
            isSlide = false;
            StopAllCoroutines();
        }else if (physicCheck.isOnWall)
        {
            wallJump = true;
            Vector2 forceDir = new Vector2(-inputDirection.x, 2f) * wallJumpForce;
            rb2d.AddForce(forceDir, ForceMode2D.Impulse);
        }
    }
    
    private void GameInput_OnAttackAction(object sender, EventArgs e)
    {
        isAttack = true;
        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    private void Character_OnTakeDamage(object sender, Character.OnTakeDamageArgs e)
    {
        isHurt = true;
        rb2d.velocity = Vector2.zero;
        
        Vector2 dir = new Vector2(transform.position.x - e.transform.position.x, 0).normalized;
        //施加一个由攻击者指向玩家的冲击力
        rb2d.AddForce(dir * hurtForce, ForceMode2D.Impulse);
    }
    private void Character_OnDead(object sender, EventArgs e)
    {
        isDead = true;
        GameInput.Instance.GetPlayerInput().GamePlay.Disable();
    }
    private void GameInput_OnSlideAction(object sender, EventArgs e)
    {
        if (!isSlide && physicCheck.isGround && currentCharacter.currentPower >= slidePowerCost)
        {
            isSlide = true;
            var targetPos = new Vector3(transform.position.x + slideDistance * transform.localScale.x, transform.position.y);

            gameObject.layer = LayerMask.NameToLayer("Enemy");//先把自己改成敌人Layer 规避攻击
            StartCoroutine(TriggerSlide(targetPos));

            currentCharacter.OnSlide(slidePowerCost);
        }
    }
    private IEnumerator TriggerSlide(Vector3 target)
    {
        do
        {
            yield return null;
            if (!physicCheck.isGround)//滑出地图了
            {
                break;
            }
            if ((physicCheck.touchLeftWall && transform.localScale.x < 0f) || 
                (physicCheck.touchRightWall && transform.localScale.x > 0f))
            {
                //撞墙了停止滑行
                isSlide = false;
                break;
            }
            //向目标位置以一点速度移动
            rb2d.MovePosition(new Vector2(transform.position.x + transform.localScale.x * slideSpeed, transform.position.y));
        } while (Mathf.Abs(target.x - transform.position.x) > 0.1f);
        isSlide = false;
        //到目的地后停止滑行并恢复层级
        gameObject.layer = LayerMask.NameToLayer("Player");
    }

    private void CheckState()
    {
        coll.sharedMaterial = physicCheck.isGround? normal: wall;
        //根据在墙上和是否着地 更新y方向速度
        if (physicCheck.isOnWall)
        {
            if (physicCheck.isGround)
            {
                rb2d.velocity = new Vector2(rb2d.velocity.x, 0);//软着陆
            }
            else if (wallJump)
            {
                
            }
            else//如果在下滑，施加一个反方向的速度，为几速度就是多少
            {
                rb2d.velocity = new Vector2(rb2d.velocity.x, -1 * wallSlideSpeed);
            }
        }
        else
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, rb2d.velocity.y);
        }

        if (wallJump && rb2d.velocity.y < 0)
        {
            wallJump = false;
        }
    }
    public Rigidbody2D GetRigidbody2D()
    {
        return rb2d;
    }

    public Vector2 GetInputDirection()
    {
        return inputDirection;
    }
}

