using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;        // 基础移动速度
    public float acceleration = 20f;    // 加速度（用于平滑速度变化）
    public float damping = 0.9f;        // 阻尼（减少滑动）

    [Header("Rotation")]
    public bool faceMoveDirection = true;   // 是否朝向移动方向

    private Rigidbody2D rb;
    private Vector2 inputDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;  // 2D 平面游戏不需要重力
        rb.freezeRotation = true; // 不受物理旋转影响
    }

    void Update()
    {
        // 获取输入
        inputDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        // 可选：旋转面朝移动方向
        if (faceMoveDirection && inputDir.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(inputDir.y, inputDir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, angle), 0.2f);
        }
    }

    void FixedUpdate()
    {
        // 平滑插值计算速度
        Vector2 desired = inputDir * moveSpeed;
        Vector2 vel = Vector2.Lerp(rb.velocity, desired, acceleration * Time.fixedDeltaTime);
        rb.velocity = vel * damping;
    }
}
