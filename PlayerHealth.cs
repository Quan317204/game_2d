using System.Collections; // Cần thiết để sử dụng Coroutine (IEnumerator)
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Death Settings")]
    [Tooltip("Thời gian chờ hoạt ảnh chết chạy xong trước khi hiện Game Over")]
    public float deathDelay = 1.2f; // Tùy chỉnh con số này khớp với độ dài Animation chết của bạn

    private bool isDead = false;
    private Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>(); // Lấy Animator của nhân vật
        
        // Khởi tạo hiển thị thanh máu lên UI ngay khi bắt đầu game
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHPDisplay(currentHealth, maxHealth);
        }
    }

    // Hàm này được gọi từ quái vật (MonsterAI)
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Ép giới hạn không cho máu âm
        
        // Cập nhật lên UI thông qua Singleton
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHPDisplay(currentHealth, maxHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        
        // 1. Kích hoạt hoạt ảnh chết (Dựa theo ảnh bạn cung cấp, tham số là IsDead)
        if (animator != null)
        {
            animator.SetBool("IsDead", true);
        }

        // 2. Khóa Script PlayerController để người chơi không thể di chuyển hay đánh tiếp
        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.enabled = false;
        }

        // 3. Dừng hẳn các tác động vật lý (tránh việc nhân vật chết vẫn trượt đi)
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // 4. Bắt đầu đếm ngược thời gian để hiện UI Game Over
        StartCoroutine(WaitAndGameOver());
    }

    private IEnumerator WaitAndGameOver()
    {
        // Hệ thống sẽ đợi ở dòng này đúng bằng số giây của deathDelay
        yield return new WaitForSeconds(deathDelay);
        
        // Thông báo cho GameManager kích hoạt màn hình Game Over và dừng thời gian
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}