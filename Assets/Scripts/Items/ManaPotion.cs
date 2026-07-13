using UnityEngine;

public class ManaPotion : MonoBehaviour
{
    [Header("Chỉ số bình mana")]
    public int manaAmount = 20;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log($"Nhặt được bình mana, hồi {manaAmount} mana (chưa gắn vào Player).");

        Destroy(gameObject);
    }
}