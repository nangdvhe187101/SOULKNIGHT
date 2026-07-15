using UnityEngine;

public class PotionInventory : MonoBehaviour
{
    public static PotionInventory Instance;

    public int HpCount { get; private set; }
    public int ManaCount { get; private set; }
    public int ShieldCount { get; private set; }

    public System.Action OnInventoryChanged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // giữ lại khi chuyển Scene (Lobby <-> Game)
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        LoadFromPrefs();
    }

    void LoadFromPrefs()
    {
        HpCount = PlayerPrefs.GetInt("PotionHp", 0);
        ManaCount = PlayerPrefs.GetInt("PotionMana", 0);
        ShieldCount = PlayerPrefs.GetInt("PotionShield", 0);
        OnInventoryChanged?.Invoke();
    }

    public void AddHp(int amount)
    {
        HpCount += amount;
        Save();
    }

    public void AddMana(int amount)
    {
        ManaCount += amount;
        Save();
    }

    public void AddShield(int amount)
    {
        ShieldCount += amount;
        Save();
    }

    public bool UseHp()
    {
        if (HpCount <= 0) return false;
        HpCount--;
        Save();
        return true;
    }

    public bool UseMana()
    {
        if (ManaCount <= 0) return false;
        ManaCount--;
        Save();
        return true;
    }

    public bool UseShield()
    {
        if (ShieldCount <= 0) return false;
        ShieldCount--;
        Save();
        return true;
    }

    void Save()
    {
        PlayerPrefs.SetInt("PotionHp", HpCount);
        PlayerPrefs.SetInt("PotionMana", ManaCount);
        PlayerPrefs.SetInt("PotionShield", ShieldCount);
        PlayerPrefs.Save();
        OnInventoryChanged?.Invoke();
    }
}