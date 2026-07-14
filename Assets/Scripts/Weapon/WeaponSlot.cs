using UnityEngine;

public class WeaponSlot : MonoBehaviour
{
    [Header("Thông tin vũ khí")]
    public string weaponName;
    public Sprite weaponSprite;
    public int damage = 10;
    public float fireRate = 0.3f;
    public float bulletSpeed = 15f;
    public GameObject bulletPrefab;

    [Header("Hiển thị")]
    public SpriteRenderer weaponSpriteRenderer;
    public Transform firePoint;

    private bool isActive = false;

    public void Activate()
    {
        isActive = true;
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        isActive = false;
        gameObject.SetActive(false);
    }
}