using UnityEngine;

public class ManaPotion : MonoBehaviour
{
    public int manaAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            if (stats.currentEnergy >= stats.maxEnergy)
            {
                Debug.Log("Mana đã đầy, không hồi!");
                return;
            }

            stats.HealEnergy(manaAmount);
            Debug.Log($"Hồi {manaAmount} mana!");
        }

        Destroy(gameObject);
    }
}