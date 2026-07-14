using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    public string enemyName = "Enemy";
    public int maxHP = 30;
    public int damage = 5;
    public float moveSpeed = 2f;
    public float detectionRange = 6f;
    public float attackRange = 1f;
    public float attackCooldown = 1f;
    public System.Action OnDiedCallback;

    [Header("Rơi đồ khi chết")]
    [Tooltip("Prefab đồng xu")]
    public GameObject coinPrefab;

    [Tooltip("Prefab bình máu")]
    public GameObject healthPotionPrefab;

    [Tooltip("Prefab bình mana")]
    public GameObject manaPotionPrefab;

    [Tooltip("Prefab khiên")]
    public GameObject shieldPotionPrefab;

    [Header("Tỷ lệ rơi đồ (đơn vị %, phần còn lại tự động là KHÔNG rơi gì)")]
    [Range(0f, 100f)]
    [Tooltip("VD 50 = 50% cơ hội rơi Coin")]
    public float coinDropPercent = 50f;

    [Range(0f, 100f)]
    [Tooltip("VD 10 = 10% cơ hội rơi Bình máu")]
    public float healthDropPercent = 10f;

    [Range(0f, 100f)]
    [Tooltip("VD 10 = 10% cơ hội rơi Bình mana")]
    public float manaDropPercent = 10f;

    [Range(0f, 100f)]
    [Tooltip("VD 5 = 5% cơ hội rơi Khiên")]
    public float shieldDropPercent = 5f;

    // Phần còn lại (100 - coin - health - mana - shield)
    // sẽ tự động là không rơi gì.
    public int minCoinDrop = 1;
    public int maxCoinDrop = 3;

    protected int currentHP;
    protected float attackTimer;
    protected Transform player;
    protected Rigidbody2D rb;
    protected SpriteRenderer sr;
    protected Animator anim;
    protected bool isDead = false;

    protected bool hasHurtParam;
    protected bool hasDieParam;

    protected virtual void Start()
    {
        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        hasHurtParam = HasParam(anim, "Hurt", AnimatorControllerParameterType.Trigger);
        hasDieParam = HasParam(anim, "Die", AnimatorControllerParameterType.Trigger);

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("Enemy"),
            LayerMask.NameToLayer("Player"));
    }

    protected virtual void Update()
    {
        if (isDead) return;

        attackTimer -= Time.deltaTime;
    }

    public void TakeDamage(int dmg)
    {
        if (isDead) return;

        currentHP -= dmg;

        if (DamagePopupManager.Instance != null)
            DamagePopupManager.Instance.ShowDamage(dmg, transform.position);

        StartCoroutine(HitFlash());

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            if (hasHurtParam)
                anim.SetTrigger("Hurt");
        }
    }

    System.Collections.IEnumerator HitFlash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    protected virtual void Die()
    {
        isDead = true;

        if (hasDieParam)
            anim.SetTrigger("Die");

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        OnDiedCallback?.Invoke();

        // Random rơi đồ khi quái chết
        DropLoot();

        float destroyDelay = hasDieParam ? 1.2f : 0.1f;
        Destroy(gameObject, destroyDelay);
    }

    protected float DistanceToPlayer()
    {
        if (player == null) return 999f;

        return Vector2.Distance(transform.position, player.position);
    }

    protected void FlipTowardPlayer()
    {
        if (player == null || sr == null) return;

        sr.flipX = player.position.x > transform.position.x;
    }

    protected void DealDamageToPlayer()
    {
        if (player == null) return;

        // Tìm PlayerStats trên nhân vật
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.TakeDamage(damage);
            Debug.Log($"{enemyName} đánh player {damage} dmg");
        }
    }

    // Random rơi đồ theo % cụ thể:
    // Coin / Bình máu / Bình mana / Khiên / Không rơi gì
    void DropLoot()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < coinDropPercent)
        {
            SpawnCoins();
        }
        else if (roll < coinDropPercent + healthDropPercent)
        {
            if (healthPotionPrefab != null)
                Instantiate(healthPotionPrefab, transform.position, Quaternion.identity);
        }
        else if (roll < coinDropPercent + healthDropPercent + manaDropPercent)
        {
            if (manaPotionPrefab != null)
                Instantiate(manaPotionPrefab, transform.position, Quaternion.identity);
        }
        else if (roll < coinDropPercent + healthDropPercent + manaDropPercent + shieldDropPercent)
        {
            if (shieldPotionPrefab != null)
                Instantiate(shieldPotionPrefab, transform.position, Quaternion.identity);
        }
        // else:
        // Rơi vào phần trăm còn lại -> không rơi gì cả.
    }

    // Sinh coin theo số lượng ngẫu nhiên
    void SpawnCoins()
    {
        if (coinPrefab == null) return;

        int amount = Random.Range(minCoinDrop, maxCoinDrop + 1);

        for (int i = 0; i < amount; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-0.5f, 0.5f),
                Random.Range(-0.5f, 0.5f),
                0
            );

            Instantiate(coinPrefab, transform.position + offset, Quaternion.identity);
        }
    }

    protected bool HasParam(Animator a, string name, AnimatorControllerParameterType type)
    {
        if (a == null) return false;

        foreach (var p in a.parameters)
        {
            if (p.name == name && p.type == type)
                return true;
        }

        return false;
    }
}