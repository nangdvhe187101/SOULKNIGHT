using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    [Header("Chỉ số nhân vật")]
    public int maxHp;
    public int maxShield;
    public int maxEnergy;

    // ← đổi private thành public
    public int currentHp;
    public int currentShield;
    public int currentEnergy;

    [Header("UI Thanh chỉ số")]
    public Slider sliderHp;
    public Slider sliderShield;
    public Slider sliderEnergy;

    [Header("UI Text chỉ số")]
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI shieldText;
    public TextMeshProUGUI energyText;

    void Start()
    {
        int hp = PlayerPrefs.GetInt("SelectedCharacterHp", -1);
        int shield = PlayerPrefs.GetInt("SelectedCharacterShield", -1);
        int energy = PlayerPrefs.GetInt("SelectedCharacterEnergy", -1);

        maxHp = hp == -1 ? 7 : hp;
        maxShield = shield == -1 ? 5 : shield;
        maxEnergy = energy == -1 ? 6 : energy;

        currentHp = maxHp;
        currentShield = maxShield;
        currentEnergy = maxEnergy;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (sliderHp != null)
        {
            sliderHp.maxValue = maxHp;
            sliderHp.value = currentHp;
        }
        if (sliderShield != null)
        {
            sliderShield.maxValue = maxShield;
            sliderShield.value = currentShield;
        }
        if (sliderEnergy != null)
        {
            sliderEnergy.maxValue = maxEnergy;
            sliderEnergy.value = currentEnergy;
        }

        if (hpText != null) hpText.text = $"{currentHp}/{maxHp}";
        if (shieldText != null) shieldText.text = $"{currentShield}/{maxShield}";
        if (energyText != null) energyText.text = $"{currentEnergy}/{maxEnergy}";
    }

    public void TakeDamage(int damage)
    {
        if (currentShield > 0)
        {
            int shieldDamage = Mathf.Min(damage, currentShield);
            currentShield -= shieldDamage;
            damage -= shieldDamage;

            if (sliderShield != null) sliderShield.value = currentShield;
            if (shieldText != null) shieldText.text = $"{currentShield}/{maxShield}";
        }

        if (damage > 0)
        {
            currentHp -= damage;
            currentHp = Mathf.Clamp(currentHp, 0, maxHp);

            if (sliderHp != null) sliderHp.value = currentHp;
            if (hpText != null) hpText.text = $"{currentHp}/{maxHp}";

            if (currentHp <= 0) Die();
        }
    }

    public void TakeShieldDamage(int damage)
    {
        currentShield -= damage;
        currentShield = Mathf.Clamp(currentShield, 0, maxShield);
        if (sliderShield != null) sliderShield.value = currentShield;
        if (shieldText != null) shieldText.text = $"{currentShield}/{maxShield}";
    }

    public void UseEnergy(int amount)
    {
        currentEnergy -= amount;
        currentEnergy = Mathf.Clamp(currentEnergy, 0, maxEnergy);
        if (sliderEnergy != null) sliderEnergy.value = currentEnergy;
        if (energyText != null) energyText.text = $"{currentEnergy}/{maxEnergy}";
    }

    // ── THÊM 3 HÀM HEAL ────────────────────────────
    public void HealHP(int amount)
    {
        if (currentHp >= maxHp) return;
        currentHp = Mathf.Min(currentHp + amount, maxHp);
        if (sliderHp != null) sliderHp.value = currentHp;
        if (hpText != null) hpText.text = $"{currentHp}/{maxHp}";
    }

    public void HealEnergy(int amount)
    {
        if (currentEnergy >= maxEnergy) return;
        currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
        if (sliderEnergy != null) sliderEnergy.value = currentEnergy;
        if (energyText != null) energyText.text = $"{currentEnergy}/{maxEnergy}";
    }

    public void HealShield(int amount)
    {
        if (currentShield >= maxShield) return;
        currentShield = Mathf.Min(currentShield + amount, maxShield);
        if (sliderShield != null) sliderShield.value = currentShield;
        if (shieldText != null) shieldText.text = $"{currentShield}/{maxShield}";
    }
    // ───────────────────────────────────────────────

    void Die()
    {
        Debug.Log("Nhân vật đã chết!");
        if (GameManager.Instance != null)
            GameManager.Instance.ShowGameOver();
    }
}