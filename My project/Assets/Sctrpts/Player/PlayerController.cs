using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动速度")]
    public PlayerStats playerStats;
    [Header("边界管理器")]
    public GroundManger areaBounds;
    [Header("旋转速度")]
    public float rotationSpeed = 10f;
    [Header("初始位置")]
    public Vector3 startPosition = new Vector3(0, 0.5f, 0);

    private Rigidbody rb;
    private Vector3 moveDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = false;
        if (areaBounds == null)
            areaBounds = FindObjectOfType<GroundManger>();
        transform.position = startPosition;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        moveDirection = new Vector3(horizontal, 0f, vertical).normalized;
    }

    void FixedUpdate()
    {
        if (areaBounds == null)
            return;

        // 此处没有接入战斗系统，暂时直接使用基础移动速度
        Vector3 targetVelocity = moveDirection * playerStats.baseMoveSpeed;
        rb.velocity = new Vector3(targetVelocity.x, rb.velocity.y, targetVelocity.z);

        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
        else
        {
            // 去掉惯性
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
        }

        // 边界限制：通过 MovePosition 进行位置约束
        Vector3 clampedPos = rb.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, areaBounds.MinX, areaBounds.MaxX);
        clampedPos.z = Mathf.Clamp(clampedPos.z, areaBounds.MinZ, areaBounds.MaxZ);
        clampedPos.y = startPosition.y; // 保持高度恒定

        rb.MovePosition(clampedPos);
    }
}