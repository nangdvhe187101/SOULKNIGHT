using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("UI")]
    public TextMeshProUGUI coinText;

    private int totalCoins = 0;

    void Awake()
    {
        // Singleton — chỉ có 1 CoinManager trong scene
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = $"{totalCoins}";
    }
    public int GetTotalCoins()
    {
        return totalCoins;
    }
}