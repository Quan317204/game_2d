
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint; // Đối tượng trống đặt ở rìa vũ khí
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;   // Layer của Quái vật
    [SerializeField] private float attackDamage = 25f;

    private Animator animator;
    private bool isGrounded;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
        HandleAttack();
        UpdateAnimation();
    }

    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        if (moveInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void HandleAttack()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                animator.SetTrigger("Attack");

                // Phát hiện tất cả quái vật nằm trong tầm đánh hình cầu
                Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

                // Gây sát thương lên từng con quái trúng đòn
                foreach (Collider2D enemy in hitEnemies)
                {
                    // Kiểm tra script lính thường
                    EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
                    // Kiểm tra script Boss
                    EnemyHealthBoss bossHealth = enemy.GetComponent<EnemyHealthBoss>();

                    if (enemyHealth != null)
                    {
                        enemyHealth.TakeDamage(attackDamage);
                    }
                    else if (bossHealth != null) 
                    {
                        bossHealth.TakeDamage(attackDamage);
                    }
                }
            }
        }
    private void HandleJump()
    {
        // Cập nhật trạng thái mặt đất trước khi check nút nhảy
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool isJumping = !isGrounded;

        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isJumping", isJumping);
    }

    // Chỉ chạy trong cửa sổ Editor để vẽ vòng tròn tầm đánh trực quan
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}