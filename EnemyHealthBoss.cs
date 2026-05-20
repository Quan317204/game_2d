using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBoss : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Score Settings")]
    [Tooltip("Số điểm cộng thêm khi tiêu diệt Boss")]
    [SerializeField] private int scoreValue = 100; // <--- Thêm biến này

    [Header("UI Components")]
    [SerializeField] private Image fillImage; 
    [SerializeField] private GameObject healthBarCanvas; 

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthBar()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = currentHealth / maxHealth;
        }
        else
        {
            Debug.LogWarning("Cảnh báo: Chưa kéo thả ô 'Fill' vào Inspector của: " + gameObject.name);
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " đã bị tiêu diệt!");

        // <--- BẮT ĐẦU ĐOẠN THÊM MỚI --->
        // Cộng điểm thông qua GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }
        // <--- KẾT THÚC ĐOẠN THÊM MỚI --->

        // 1. Gọi hàm Die() bên MonsterAI để dừng đi lại và phát Animation Death
        MonsterAI ai = GetComponent<MonsterAI>();
        if (ai != null)
        {
            ai.Die();
        }

        // 2. Tắt Collider để Player không tiếp tục dính sát thương hoặc mắc kẹt vào xác Boss
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // 3. Đợi 2 giây (để Animation chạy xong) rồi mới gọi màn hình Victory
        Invoke("TriggerVictory", 2f);

        // 4. Hủy Object quái vật sau 2.5 giây 
        Destroy(gameObject, 2.5f); 
    }

    // Hàm phụ trợ được gọi bởi Invoke
    private void TriggerVictory()
    {
        // Đảm bảo GameManager tồn tại rồi mới gọi hàm
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Victory();
        }
    }
}