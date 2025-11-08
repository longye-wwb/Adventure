using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicCheck : MonoBehaviour
{
    [Header("状态")] 
    private bool isPlayer;
    public bool isGround {get; private set;}
    public bool isOnWall {get; private set;}
    public bool touchLeftWall{get; private set;}
    public bool touchRightWall{get; private set;}
    public bool isLeftGround{get; private set;}
    public bool isRightGround{get; private set;}
  
    [Header("参数")]
    [SerializeField]private float checkRadius;
    [SerializeField]private Vector2 bottomOffset;
    [SerializeField]private Vector2 slideBottomOffset;
    [SerializeField]private Vector2 bottomLeftOffset;
    [SerializeField]private Vector2 bottomRightOffset;
    [SerializeField]private Vector2 leftOffset;
    [SerializeField]private Vector2 rightOffset;
    [SerializeField]private LayerMask groundLayer;
    
    private CapsuleCollider2D coll;
    private PlayerController playerController;
    private Rigidbody2D rb;

    private void Awake()
    {
        isPlayer = transform.CompareTag("Player"); 
        coll = GetComponent<CapsuleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        if (isPlayer)
        {
            playerController = GetComponent<PlayerController>();
        }
        isGround = true;//如果刚进来为false 会有问题
        isLeftGround = true;//如果刚进来为false 会有问题
        isRightGround = true;//如果刚进来为false 会有问题
    }

    void Update()
    {
        Check();
    }

    private void Check()
    {
        int faceDir = 0;
        if (transform.localScale.x > 0)
        {
            faceDir = 1;
        }
        else if (transform.localScale.x < 0)
        {
            faceDir = -1;
        }
        bottomOffset = new Vector2(faceDir * coll.offset.x, coll.bounds.size.y / 2 - coll.offset.y);
        //目的是检测墙壁下方的地面，实现"从墙壁滑落到地面"的平滑过渡
        slideBottomOffset = new Vector2(faceDir * coll.offset.x, coll.bounds.size.y / 2 - coll.offset.y + checkRadius);
        bottomLeftOffset = new Vector2(faceDir * coll.offset.x - coll.bounds.size.x / 2, coll.bounds.size.y / 2 - coll.offset.y);
        bottomRightOffset = new Vector2(faceDir * coll.offset.x + coll.bounds.size.x / 2, coll.bounds.size.y / 2 - coll.offset.y);
        leftOffset = new Vector2(faceDir * coll.offset.x - coll.bounds.size.x / 2, coll.bounds.size.y / 2);
        rightOffset = new Vector2(faceDir * coll.offset.x + coll.bounds.size.x / 2, coll.bounds.size.y / 2);
        if (isOnWall)
        {
            isGround = Physics2D.OverlapCircle((Vector2)transform.position + slideBottomOffset, checkRadius, groundLayer);
        }
        else
        {
            isGround = Physics2D.OverlapCircle((Vector2)transform.position + bottomOffset, checkRadius, groundLayer);
        }
        isLeftGround = Physics2D.OverlapCircle((Vector2)transform.position + bottomLeftOffset, checkRadius, groundLayer);
        isRightGround = Physics2D.OverlapCircle((Vector2)transform.position + bottomRightOffset, checkRadius, groundLayer);
        
        touchLeftWall = Physics2D.OverlapCircle((Vector2)transform.position + leftOffset, checkRadius, groundLayer);
        touchRightWall = Physics2D.OverlapCircle((Vector2)transform.position + rightOffset, checkRadius, groundLayer);
        if (isPlayer)
        {
          
            bool leftOnWall = touchLeftWall && playerController.GetInputDirection().x < 0f;
            bool rightOnWall = touchRightWall && playerController.GetInputDirection().x > 0f;
            //如果角色正在下落时,左侧贴墙 + 向左移动 || 右侧贴墙 + 向右移动
            isOnWall = (leftOnWall || 
                        rightOnWall )&& 
                     rb.velocity.y < 0;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere((Vector2)transform.position + bottomOffset, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + bottomLeftOffset, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + bottomRightOffset, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + leftOffset, checkRadius);
        Gizmos.DrawWireSphere((Vector2)transform.position + rightOffset, checkRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere((Vector2)transform.position + slideBottomOffset, checkRadius);
    }
    
}
