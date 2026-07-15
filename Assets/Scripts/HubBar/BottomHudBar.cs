using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BottomHudBar : MonoBehaviour
{
    [Header("Ô 1 - 2: Icon vũ khí")]
    public Image weaponIcon1;
    public Image weaponIcon2;

    [Header("Ô 3: Bình máu")]
    public Image hpPotionIcon;
    public TextMeshProUGUI hpPotionCountText;

    [Header("Ô 4: Bình mana")]
    public Image manaPotionIcon;
    public TextMeshProUGUI manaPotionCountText;

    [Header("Ô 5: Khiên")]
    public Image shieldPotionIcon;
    public TextMeshProUGUI shieldPotionCountText;

    private PotionInventory subscribedInventory;

    void OnEnable()
    {
        StartCoroutine(WaitAndSubscribe());
    }

    IEnumerator WaitAndSubscribe()
    {
        // Đợi tới khi PotionInventory.Instance tồn tại (phòng trường hợp Awake của nó chưa chạy)
        while (PotionInventory.Instance == null)
            yield return null;

        subscribedInventory = PotionInventory.Instance;
        subscribedInventory.OnInventoryChanged += RefreshPotionUI;
        RefreshPotionUI(); // đồng bộ ngay số hiện tại
    }

    void OnDisable()
    {
        if (subscribedInventory != null)
            subscribedInventory.OnInventoryChanged -= RefreshPotionUI;
    }

    void RefreshPotionUI()
    {
        Debug.Log($"RefreshPotionUI chạy! Hp={PotionInventory.Instance.HpCount}, hpText null? {hpPotionCountText == null}");
        UpdatePotionCount("hp", PotionInventory.Instance.HpCount);
        UpdatePotionCount("mana", PotionInventory.Instance.ManaCount);
        UpdatePotionCount("shield", PotionInventory.Instance.ShieldCount);
    }

    public void SetWeaponIcon(int slot, Sprite icon)
    {
        if (icon == null) return;
        if (slot == 1 && weaponIcon1 != null) weaponIcon1.sprite = icon;
        else if (slot == 2 && weaponIcon2 != null) weaponIcon2.sprite = icon;
    }

    public void UpdatePotionCount(string type, int count)
    {
        switch (type)
        {
            case "hp": if (hpPotionCountText != null) hpPotionCountText.text = count.ToString(); break;
            case "mana": if (manaPotionCountText != null) manaPotionCountText.text = count.ToString(); break;
            case "shield": if (shieldPotionCountText != null) shieldPotionCountText.text = count.ToString(); break;
        }
    }
}