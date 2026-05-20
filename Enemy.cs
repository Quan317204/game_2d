using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float distance = 5f;
    [SerializeField] private LayerMask groundLayer;

    private Vector3 startPos;
    private bool movingRight = true;
    private Collider2D col; // Lấy khung va chạm của quái vật

    void Start()
    {
        startPos = transform.position;
        col = GetComponent<Collider2D>(); 
    }

    void Update()
    {
        // 1. Check giới hạn khoảng cách
        float leftBound = startPos.x - distance;
        float rightBound = startPos.x + distance;
        bool reachedBound = (movingRight && transform.position.x >= rightBound) || 
                            (!movingRight && transform.position.x <= leftBound);

        // 2. Tự động tính toán vị trí bắn tia dựa vào kích thước quái vật
        float direction = movingRight ? 1f : -1f;
        Vector2 center = col.bounds.center;
        float width = col.bounds.extents.x;
        float height = col.bounds.extents.y;

        // Điểm mép ngoài cùng trước ngực (Check tường)
        Vector2 frontCenter = new Vector2(center.x + (width * direction), center.y);
        // Điểm ở dưới cùng mũi chân (Check vực)
        Vector2 frontBottom = new Vector2(center.x + (width * direction), center.y - height);

        // Bắn tia
        bool hittingWall = Physics2D.Raycast(frontCenter, Vector2.right * direction, 0.1f, groundLayer);
        bool hittingLedge = !Physics2D.Raycast(frontBottom, Vector2.down, 0.5f, groundLayer);

        // Nếu đụng tường HOẶC hết đường HOẶC quá distance -> Quay đầu
        if (reachedBound || hittingWall || hittingLedge)
        {
            movingRight = !movingRight;
            Flip();
        }

        // Di chuyển
        transform.Translate((movingRight ? Vector3.right : Vector3.left) * speed * Time.deltaTime);
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // Vẽ tia trong Scene để bạn dễ quan sát
    private void OnDrawGizmos()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c == null) return;

        float dir = movingRight ? 1f : -1f;
        Vector2 center = c.bounds.center;
        float w = c.bounds.extents.x;
        float h = c.bounds.extents.y;

        Vector2 fCenter = new Vector2(center.x + (w * dir), center.y);
        Vector2 fBottom = new Vector2(center.x + (w * dir), center.y - h);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(fCenter, fCenter + (Vector2.right * dir * 0.1f));
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(fBottom, fBottom + (Vector2.down * 0.5f));
    }
}