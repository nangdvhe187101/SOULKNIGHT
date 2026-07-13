using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    [Header("Chỉ số bình máu")]
    public int healAmount = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log($"Nhặt được bình máu, hồi {healAmount} máu (chưa gắn vào Player).");

        Destroy(gameObject);
    }
}