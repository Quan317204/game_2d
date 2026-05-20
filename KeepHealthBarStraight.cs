// using UnityEngine;

// public class KeepHealthBarStraight : MonoBehaviour
// {
//     private Vector3 originalScale;

//     void Start()
//     {
//         // Lưu lại kích thước ban đầu của thanh máu
//         originalScale = transform.localScale;
//     }

//     void LateUpdate()
//     {
//         // Đảm bảo Scale của thanh máu luôn dương theo trục X, bất kể quái quay hướng nào
//         if (transform.parent.localScale.x < 0)
//         {
//             transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
//         }
//         else
//         {
//             transform.localScale = originalScale;
//         }
//     }
// }
using UnityEngine;

public class KeepHealthBarStraight : MonoBehaviour
{
    private Vector3 originalScale;

    void Start()
    {
        // Lưu lại kích thước ban đầu chuẩn của thanh máu
        originalScale = transform.localScale;
    }

    void LateUpdate()
    {
        if (transform.parent == null) return;

        // Đảm bảo Scale của thanh máu luôn dương, tự động bù trừ khi quái vật cha lật Scale
        if (transform.parent.localScale.x < 0)
        {
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        }
        else
        {
            transform.localScale = originalScale;
        }

        // Khóa cứng góc xoay luôn thẳng thớm, không bị nghiêng theo quái
        transform.rotation = Quaternion.identity;
    }
}