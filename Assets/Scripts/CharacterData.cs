using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Soul Knight/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Thông tin cơ bản")]
    public string characterName = "Knight";
    public int characterIndex = 0;
    public Sprite characterSprite;

    [Header("Stats (giá trị thật, hiển thị bằng số)")]
    public int hpValue = 7;
    public int shieldValue = 5;
    public int energyValue = 6;

    [Header("Vũ khí trang bị")]
    public Sprite weaponIcon;

    [Header("Chiêu thức")]
    public Sprite skillIcon;
    public string skillName = "Tên chiêu thức";
    [TextArea(2, 4)] public string skillDescription = "Mô tả chiêu thức ở đây";

    [Header("Đánh giá")]
    [Range(1, 5)] public int starRating = 3;

    [Header("Vũ khí mặc định")]
    public GameObject defaultWeaponPrefab;
    public Sprite defaultWeaponSprite;

    // ── THÊM PHẦN NÀY ──────────────────────────
    [Header("Bắn đạn")]
    public GameObject bulletPrefab;          // prefab đạn (để trống = dùng đạn mặc định)
    public float fireRate = 0.3f;         // giây giữa 2 phát (nhỏ = bắn nhanh)
    public int damage = 10;           // sát thương mỗi viên
    public float bulletSpeed = 10f;          // tốc độ đạn
    // ───────────────────────────────────────────
}