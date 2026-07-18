using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    public int healAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (PotionInventory.Instance != null)
            PotionInventory.Instance.AddHp(healAmount);

        Debug.Log($"Nhặt {healAmount} bình máu, cộng vào kho!");
        Destroy(gameObject);
    }
}