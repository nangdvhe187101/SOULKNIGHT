using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    public int healAmount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            // Chỉ hồi nếu chưa đầy máu
            if (stats.currentHp >= stats.maxHp)
            {
                Debug.Log("Máu đã đầy, không hồi!");
                return;
            }

            stats.HealHP(healAmount);
            Debug.Log($"Hồi {healAmount} máu!");
        }

        Destroy(gameObject);
    }
}