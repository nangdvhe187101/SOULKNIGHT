using UnityEngine;

public class ManaPotion : MonoBehaviour
{
    public int manaAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (PotionInventory.Instance != null)
            PotionInventory.Instance.AddMana(manaAmount);

        Debug.Log($"Nhặt {manaAmount} bình mana, cộng vào kho!");
        Destroy(gameObject);
    }
}