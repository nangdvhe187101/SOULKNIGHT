using UnityEngine;

public class PotionUseController : MonoBehaviour
{
    public PlayerStats playerStats;

    [Header("Lượng hồi mỗi lần dùng")]
    public int hpHealPerUse = 2;
    public int manaHealPerUse = 2;
    public int shieldHealPerUse = 2;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha3)) UseHp();
        if (Input.GetKeyDown(KeyCode.Alpha4)) UseMana();
        if (Input.GetKeyDown(KeyCode.Alpha5)) UseShield();
    }

    void UseHp()
    {
        if (PotionInventory.Instance == null || playerStats == null) return;
        if (PotionInventory.Instance.UseHp())
            playerStats.HealHP(hpHealPerUse);
        else
            Debug.Log("Không còn bình máu!");
    }

    void UseMana()
    {
        if (PotionInventory.Instance == null || playerStats == null) return;
        if (PotionInventory.Instance.UseMana())
            playerStats.HealEnergy(manaHealPerUse);
        else
            Debug.Log("Không còn bình mana!");
    }

    void UseShield()
    {
        if (PotionInventory.Instance == null || playerStats == null) return;
        if (PotionInventory.Instance.UseShield())
            playerStats.HealShield(shieldHealPerUse);
        else
            Debug.Log("Không còn khiên!");
    }
}