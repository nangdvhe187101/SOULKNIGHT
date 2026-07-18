using UnityEngine;

public class Shield : MonoBehaviour
{
    public int shieldAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (PotionInventory.Instance != null)
            PotionInventory.Instance.AddShield(shieldAmount);

        Debug.Log($"Nhặt {shieldAmount} giáp, cộng vào kho!");
        Destroy(gameObject);
    }
}