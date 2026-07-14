using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("Panel")]
    public GameObject shopPanel;
    public GameObject weaponShopPanel;

    [Header("Hiển thị xu")]
    public TextMeshProUGUI coinText;

    [Header("3 slot potion (Health, Mana, Shield)")]
    public ShopItem hpPotionItem;
    public ShopItem manaPotionItem;
    public ShopItem shieldPotionItem;

    [Header("Icon + Text + Button của từng slot")]
    public Image hpIcon;
    public Image manaIcon;
    public Image shieldIcon;

    public TextMeshProUGUI hpPriceText;
    public TextMeshProUGUI manaPriceText;
    public TextMeshProUGUI shieldPriceText;

    public Button hpBuyButton;
    public Button manaBuyButton;
    public Button shieldBuyButton;

    [Header("Xu ngoài màn hình chính")]
    public TextMeshProUGUI mainCoinText;

    [Header("Nút mở shop")]
    public GameObject shopButton;

    [Header("Danh sách vũ khí trong WeaponShopPanel")]
    public ShopItem[] weaponItems;
    public Image[] weaponIcons;
    public TextMeshProUGUI[] weaponNameTexts;
    public TextMeshProUGUI[] weaponPriceTexts;
    public Button[] weaponBuyButtons;

    private int totalCoins;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // DÒNG TEST — xóa sau khi test xong
        PlayerPrefs.SetInt("TotalCoins", 9999);
        PlayerPrefs.Save();


        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        shopPanel.SetActive(false);
        weaponShopPanel.SetActive(false);

        SetupPotionSlots();
        SetupWeaponSlots();
        UpdateCoinUI(); 
    }

    void SetupPotionSlots()
    {
        // HP
        if (hpIcon != null && hpPotionItem != null)
            hpIcon.sprite = hpPotionItem.itemIcon;
        if (hpPriceText != null && hpPotionItem != null)
            hpPriceText.text = $"{hpPotionItem.price}$";
        if (hpBuyButton != null)
            hpBuyButton.onClick.AddListener(() => BuyPotion(hpPotionItem));

        // Mana
        if (manaIcon != null && manaPotionItem != null)
            manaIcon.sprite = manaPotionItem.itemIcon;
        if (manaPriceText != null && manaPotionItem != null)
            manaPriceText.text = $"{manaPotionItem.price}$";
        if (manaBuyButton != null)
            manaBuyButton.onClick.AddListener(() => BuyPotion(manaPotionItem));

        // Shield
        if (shieldIcon != null && shieldPotionItem != null)
            shieldIcon.sprite = shieldPotionItem.itemIcon;
        if (shieldPriceText != null && shieldPotionItem != null)
            shieldPriceText.text = $"{shieldPotionItem.price}$";
        if (shieldBuyButton != null)
            shieldBuyButton.onClick.AddListener(() => BuyPotion(shieldPotionItem));
    }

    void SetupWeaponSlots()
    {
        for (int i = 0; i < weaponItems.Length; i++)
        {
            if (i >= weaponBuyButtons.Length) break;

            ShopItem item = weaponItems[i];
            if (weaponIcons[i] != null && item.itemIcon != null)
                weaponIcons[i].sprite = item.itemIcon;
            if (weaponNameTexts[i] != null)
                weaponNameTexts[i].text = item.itemName;
            if (weaponPriceTexts[i] != null)
                weaponPriceTexts[i].text = $"{item.price}$";

            int index = i;
            weaponBuyButtons[i].onClick.AddListener(() => BuyWeapon(weaponItems[index]));
        }
    }

    void BuyPotion(ShopItem item)
    {
        if (item == null || totalCoins < item.price)
        {
            Debug.Log("Không đủ xu!");
            return;
        }

        totalCoins -= item.price;
        PlayerPrefs.SetInt("TotalCoins", totalCoins);

        switch (item.itemType)
        {
            case ItemType.HpPotion:
                int hp = PlayerPrefs.GetInt("PotionHp", 0);
                PlayerPrefs.SetInt("PotionHp", hp + item.value);
                break;
            case ItemType.ManaPotion:
                int mana = PlayerPrefs.GetInt("PotionMana", 0);
                PlayerPrefs.SetInt("PotionMana", mana + item.value);
                break;
            case ItemType.ShieldPotion:
                int shield = PlayerPrefs.GetInt("PotionShield", 0);
                PlayerPrefs.SetInt("PotionShield", shield + item.value);
                break;
        }

        PlayerPrefs.Save();
        UpdateCoinUI();
        Debug.Log($"Đã mua: {item.itemName}");
    }

    void BuyWeapon(ShopItem item)
    {
        if (item == null || totalCoins < item.price)
        {
            Debug.Log("Không đủ xu!");
            return;
        }

        totalCoins -= item.price;
        PlayerPrefs.SetInt("TotalCoins", totalCoins);

        // Lưu tên vũ khí đã mua
        PlayerPrefs.SetString("BoughtWeapon", item.itemName);
        PlayerPrefs.Save();

        UpdateCoinUI();
        Debug.Log($"Đã mua vũ khí: {item.itemName}");
    }

    // Nút mở shop
    public void OpenShop()
    {
        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        UpdateCoinUI();
        shopPanel.SetActive(true);

        // Ẩn nút shop
        if (shopButton != null)
            shopButton.SetActive(false);
    }

    // Nút đóng shop
    public void CloseShop()
    {
        shopPanel.SetActive(false);
        weaponShopPanel.SetActive(false);

        // Hiện lại nút shop
        if (shopButton != null)
            shopButton.SetActive(true);
    }

    // Nút mở danh sách vũ khí
    public void OpenWeaponShop()
    {
        weaponShopPanel.SetActive(true);
    }

    // Nút đóng danh sách vũ khí
    public void CloseWeaponShop()
    {
        weaponShopPanel.SetActive(false);
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = $"{totalCoins}";

        if (mainCoinText != null)
            mainCoinText.text = $"{totalCoins}";
    }
}