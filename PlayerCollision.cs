using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Biến để lưu trữ script quản lý máu của chính nhân vật này
    private PlayerHealth playerHealth;

    private void Awake()
    {
        // Lấy component PlayerHealth đang được gắn trên cùng một Object (Player)
        playerHealth = GetComponent<PlayerHealth>();
        
        if (playerHealth == null)
        {
            Debug.LogError("Lỗi: Không tìm thấy script PlayerHealth trên nhân vật!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            
            // Gọi trực tiếp GameManager thông qua Singleton Instance cực kỳ nhanh chóng
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(10); // <--- Đã sửa dòng này
            }
        }
        else if (collision.CompareTag("Enemy"))
        {
            // Gọi hàm trừ máu từ PlayerHealth thay vì GameManager
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(5);
            }
        }
    }
}