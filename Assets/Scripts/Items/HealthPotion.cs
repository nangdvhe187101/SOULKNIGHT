using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    public int healAmount = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Nếu bạn có script PlayerHealth, bạn có thể gọi:
            // other.GetComponent<PlayerHealth>().Heal(healAmount);
            
            Debug.Log($"Đã nhặt Bình Máu! Hồi {healAmount} HP");
            
            // Có thể thêm hiệu ứng (VFX) nhặt máu ở đây
            Destroy(gameObject);
        }
    }
}
