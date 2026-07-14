using UnityEngine;

public class Shield : MonoBehaviour
{
    public int shieldAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            if (stats.currentShield >= stats.maxShield)
            {
                Debug.Log("Giáp đã đầy, không hồi!");
                return;
            }

            stats.HealShield(shieldAmount);
            Debug.Log($"Hồi {shieldAmount} giáp!");
        }

        Destroy(gameObject);
    }
}