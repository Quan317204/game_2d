using UnityEngine;

public class MonsterAI : MonoBehaviour
{
    [Header("1. Patrol Settings (Cài đặt Tuần tra)")]
    [SerializeField] private float speed = 2f;      // Tốc độ đi bộ
    [SerializeField] private float distance = 5f;   // Quãng đường đi tuần từ điểm gốc
    private Vector3 startPos;                       // Điểm gốc xuất phát
    private bool movingRight = true;                // Cờ xác định hướng di chuyển

    [Header("2. Chase & Target (Cài đặt Truy đuổi)")]
    public Transform playerTarget;                  // Mục tiêu (Người chơi)
    public float chaseRange = 8f;                   // Tầm nhìn phát hiện người chơi
    public float attackRange = 2f;                  // Tầm vung vũ khí (Tính theo trục X)

    [Header("3. Combat & Cooldown (Cài đặt Chiêu thức)")]
    public float skillCooldown = 5f;                // Thời gian hồi chiêu đặc biệt
    private float currentCooldown = 0f;             // Bộ đếm thời gian hồi chiêu
    public float attackDelay = 1.2f;                // Thời gian đứng yên khi xuất chiêu
    private float nextAttackTime = 0f;              // Mốc thời gian được phép đánh đòn tiếp theo

    [Header("4. Damage Settings (Cài đặt Sát thương)")]
    public Transform attackPoint;                   // Vị trí tâm vòng tròn sát thương
    public float attackRadius = 1f;                 // Bán kính vùng sát thương
    public LayerMask playerLayer;                   // Phân loại Layer của người chơi
    public int normalDamage = 10;                   // Lượng máu trừ khi đánh thường
    public int skillDamage = 25;                    // Lượng máu trừ khi dùng chiêu (Cast)
    public float damageDelay = 0.4f;                // Độ trễ từ lúc bắt đầu đánh đến khi chạm mục tiêu

    private Animator anim;
    private bool isDead = false;
    private bool isAttacking = false;
    private bool isReturning = false;               // Cờ xác định quái đang đi về điểm gốc

    void Start()
    {
        startPos = transform.position;
        anim = GetComponent<Animator>();

        // Tự động tìm kiếm Player bằng Tag nếu chưa gán trong Inspector
        if (playerTarget == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTarget = playerObj.transform;
            else Debug.LogWarning("Không tìm thấy object nào mang Tag 'Player'!");
        }
    }

    void Update()
    {
        // Vô hiệu hóa AI nếu quái đã chết hoặc đang bận múa vũ khí
        if (isDead || isAttacking) return;

        // Xử lý giảm dần thời gian hồi chiêu theo thời gian thực (DeltaTime)
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }

        // Đo khoảng cách (Thực tế và Tuyệt đối ngang)
        float fullDistance = Vector2.Distance(transform.position, playerTarget.position);
        float horizontalDistance = Mathf.Abs(transform.position.x - playerTarget.position.x);

        // --- BỘ ĐIỀU KHIỂN MÁY TRẠNG THÁI (FSM) ---
        
        // Trạng thái: TẤN CÔNG (Người chơi nằm trong tầm vung vũ khí ngang)
        if (horizontalDistance <= attackRange)
        {
            isReturning = true;
            AttackState();
        }
        // Trạng thái: TRUY ĐUỔI (Người chơi nằm trong tầm nhìn thực tế)
        else if (fullDistance <= chaseRange)
        {
            isReturning = true;
            ChaseState();
        }
        // Trạng thái: MẤT DẤU (Người chơi ở quá xa)
        else
        {
            if (isReturning)
            {
                // Kiểm tra xem đã về đến vị trí gốc chưa (sai số 0.1f)
                if (Mathf.Abs(transform.position.x - startPos.x) > 0.1f)
                {
                    ReturnState(); 
                }
                else
                {
                    // Đã về đến nơi, trở lại tuần tra
                    isReturning = false; 
                    PatrolState();
                }
            }
            else
            {
                PatrolState();
            }
        }
    }

    // ==========================================
    // CÁC HÀM XỬ LÝ TRẠNG THÁI (STATES)
    // ==========================================

    void PatrolState()
    {
        anim.SetBool("IsWalking", true);

        float leftBound = startPos.x - distance;
        float rightBound = startPos.x + distance;

        if (movingRight)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
            if (transform.position.x >= rightBound)
            {
                movingRight = false;
                FlipTo(false); 
            }
        }
        else
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
            if (transform.position.x <= leftBound)
            {
                movingRight = true;
                FlipTo(true);
            }
        }
    }

    void ChaseState()
    {
        anim.SetBool("IsWalking", true);

        // Di chuyển tịnh tiến về vị trí của Player
        Vector2 targetPosition = new Vector2(playerTarget.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Lật mặt hướng theo Player
        if (playerTarget.position.x > transform.position.x && !movingRight)
        {
            movingRight = true;
            FlipTo(true);
        }
        else if (playerTarget.position.x < transform.position.x && movingRight)
        {
            movingRight = false;
            FlipTo(false);
        }
    }

    void ReturnState()
    {
        anim.SetBool("IsWalking", true);

        // Di chuyển tịnh tiến về điểm xuất phát
        Vector2 targetPosition = new Vector2(startPos.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Lật mặt hướng về điểm xuất phát
        if (startPos.x > transform.position.x && !movingRight)
        {
            movingRight = true;
            FlipTo(true);
        }
        else if (startPos.x < transform.position.x && movingRight)
        {
            movingRight = false;
            FlipTo(false);
        }
    }

    void AttackState()
    {
        // Chỉnh hướng quay mặt chuẩn xác trước khi ra đòn
        if (playerTarget.position.x > transform.position.x && !movingRight)
        {
            movingRight = true;
            FlipTo(true);
        }
        else if (playerTarget.position.x < transform.position.x && movingRight)
        {
            movingRight = false;
            FlipTo(false);
        }

        // Yêu cầu quái vật đứng yên
        anim.SetBool("IsWalking", false); 

        // Kiểm tra điều kiện được phép xuất chiêu
        if (Time.time >= nextAttackTime)
        {
            isAttacking = true; 

            // Logic lựa chọn đòn đánh
            if (currentCooldown <= 0)
            {
                // Dùng chiêu đặc biệt
                anim.SetTrigger("Cast");
                currentCooldown = skillCooldown; 
                Invoke("DealSkillDamage", damageDelay); 
            }
            else
            {
                // Đánh thường
                anim.SetTrigger("Attack");
                Invoke("DealNormalDamage", damageDelay); 
            }

            // Hẹn giờ mở khóa để FSM tiếp tục hoạt động
            nextAttackTime = Time.time + attackDelay;
            Invoke("UnlockMovement", attackDelay);
        }
    }

    // ==========================================
    // CÁC HÀM XỬ LÝ SÁT THƯƠNG VÀ TIỆN ÍCH
    // ==========================================

    void DealNormalDamage()
    {
        PerformDamage(normalDamage);
    }

    void DealSkillDamage()
    {
        PerformDamage(skillDamage);
    }

    void PerformDamage(int damageAmount)
    {
        if (attackPoint == null) return;

        // Quét tất cả Collider thuộc Layer của Player nằm trong vòng tròn bán kính
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);

        foreach (Collider2D player in hitPlayers)
        {
            // Tương tác trực tiếp với component máu của Player
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
            }
        }
    }

    void UnlockMovement()
    {
        isAttacking = false;
    }

    public void Die()
    {
        isDead = true;
        anim.SetBool("IsWalking", false);
        anim.SetTrigger("Death");
    }

    void FlipTo(bool faceRight)
        {
            Vector3 scale = transform.localScale;
            
            // Đã đảo ngược dấu trừ: 
            // Đi sang phải (faceRight = true) -> Ép scale X thành số ÂM
            // Đi sang trái (faceRight = false) -> Ép scale X thành số DƯƠNG
            scale.x = faceRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            
            transform.localScale = scale;
        }

    // Vẽ vùng sát thương trực quan trong Editor
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}