using UnityEngine;
using System.Collections;

public class WeaponSystem : MonoBehaviour
{
    [Header("Character Data")]
    public CharacterData characterData;

    [Header("Slot vũ khí")]
    public GameObject weaponSlot1;
    public GameObject weaponSlot2;

    [Header("Sprite Renderer")]
    public SpriteRenderer weaponSpriteRenderer1;
    public SpriteRenderer weaponSpriteRenderer2;

    [Header("Fire Point")]
    public Transform firePoint1;
    public Transform firePoint2;

    [Header("Danh sách vũ khí có thể mua")]
    public ShopItem[] availableWeapons;

    [Header("HUD")]
    public BottomHudBar hudBar;

    private bool hasWeaponSlot2 = false;

    [Header("Cấu hình bắn - Slot 1 (runtime)")]
    private GameObject bulletPrefab1;
    private float fireRate1;
    private float bulletSpeed1;
    private float damage1;

    [Header("Cấu hình bắn - Slot 2 (runtime)")]
    private GameObject bulletPrefab2;
    private float fireRate2;
    private float bulletSpeed2;
    private float damage2;

    [Header("Hiệu ứng")]
    public CameraShake cameraShake;
    public float shakeAmount = 0.1f;
    public float shakeDuration = 0.1f;

    private int currentSlot = 1;
    private float nextFireTime = 0f;
    private Vector2 aimDirection = Vector2.right;

    void Start()
    {
        if (cameraShake == null)
            cameraShake = FindFirstObjectByType<CameraShake>();

        if (hudBar == null)
            hudBar = FindFirstObjectByType<BottomHudBar>();

        if (characterData != null)
        {
            fireRate1 = characterData.fireRate;
            damage1 = characterData.damage;
            bulletSpeed1 = characterData.bulletSpeed;
            if (characterData.bulletPrefab != null)
                bulletPrefab1 = characterData.bulletPrefab;

            Debug.Log($"[{characterData.characterName}] fireRate={fireRate1} damage={damage1} speed={bulletSpeed1}");

            if (hudBar != null)
                hudBar.SetWeaponIcon(1, characterData.weaponIcon);
        }

        LoadWeaponSlot2();
        SwitchToSlot(1);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwitchToSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SwitchToSlot(2);
    }

    public void SwitchToSlot(int slot)
    {
        if (slot == 2 && !hasWeaponSlot2)
        {
            Debug.Log("Chưa mua vũ khí slot 2!");
            return;
        }

        currentSlot = slot;
        if (weaponSlot1 != null) weaponSlot1.SetActive(slot == 1);
        if (weaponSlot2 != null) weaponSlot2.SetActive(slot == 2);
    }

    public void UpdateAimDirection(Vector2 direction)
    {
        aimDirection = direction;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        SpriteRenderer currentRenderer = currentSlot == 1 ? weaponSpriteRenderer1 : weaponSpriteRenderer2;
        if (currentRenderer != null)
            currentRenderer.flipY = direction.x < 0;
    }

    public void TryShoot()
    {
        if (Time.time < nextFireTime) return;

        if (currentSlot == 1)
        {
            nextFireTime = Time.time + fireRate1;
            Shoot(bulletPrefab1, firePoint1, bulletSpeed1, damage1);
        }
        else
        {
            nextFireTime = Time.time + fireRate2;
            Shoot(bulletPrefab2, firePoint2, bulletSpeed2, damage2);
        }
    }

    void Shoot(GameObject bulletPrefab, Transform firePoint, float speed, float damage)
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = Mathf.RoundToInt(damage); 
            bulletScript.Init(aimDirection, speed);
        }

        if (cameraShake != null)
            cameraShake.Shake(shakeDuration, shakeAmount);
    }

    void LoadWeaponSlot2()
    {
        string boughtWeapon = PlayerPrefs.GetString("BoughtWeapon", "");
        Debug.Log($"BoughtWeapon: '{boughtWeapon}'");

        if (string.IsNullOrEmpty(boughtWeapon))
        {
            if (weaponSlot2 != null) weaponSlot2.SetActive(false);
            hasWeaponSlot2 = false;
            return;
        }

        foreach (var weapon in availableWeapons)
        {
            if (weapon.itemName == boughtWeapon)
            {
                Debug.Log($"Tìm thấy vũ khí: {weapon.itemName}");

                if (weaponSpriteRenderer2 != null)
                {
                    weaponSpriteRenderer2.sprite = weapon.itemIcon;
                    weaponSpriteRenderer2.transform.localScale = new Vector3(weapon.weaponScale.x, weapon.weaponScale.y, 1f);
                }

                if (hudBar != null)
                    hudBar.SetWeaponIcon(2, weapon.itemIcon);

                bulletPrefab2 = weapon.bulletPrefab;
                fireRate2 = weapon.fireRate;
                bulletSpeed2 = weapon.bulletSpeed;
                damage2 = weapon.damage;
                hasWeaponSlot2 = true;
                return;
            }
        }

        Debug.Log("Không tìm thấy vũ khí phù hợp!");
        hasWeaponSlot2 = false;
    }
}