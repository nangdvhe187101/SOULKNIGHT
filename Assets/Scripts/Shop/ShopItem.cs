using UnityEngine;

[CreateAssetMenu(fileName = "ShopItem", menuName = "Soul Knight/Shop Item")]
public class ShopItem : ScriptableObject
{
    [Header("Thông tin")]
    public string itemName = "Tên item";
    public Sprite itemIcon;
    public int price = 100;

    [Header("Hiển thị")]
    public Vector2 weaponScale = Vector2.one;

    [Header("Đạn & Thông số")]
    public GameObject bulletPrefab;   // loại đạn riêng của vũ khí này
    public float fireRate = 0.3f;
    public float bulletSpeed = 15f;
    public float damage = 10f;

    [Header("Loại item")]
    public ItemType itemType;

    [Header("Giá trị")]
    public int value = 10;
}

public enum ItemType
{
    Weapon,
    HpPotion,
    ShieldPotion,
    ManaPotion  
}