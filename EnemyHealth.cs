using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Score Settings")]
    [Tooltip("Số điểm cộng thêm khi tiêu diệt quái này")]
    [SerializeField] private int scoreValue = 20; // <--- Thêm biến này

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

        Destroy(gameObject); 
    }
}