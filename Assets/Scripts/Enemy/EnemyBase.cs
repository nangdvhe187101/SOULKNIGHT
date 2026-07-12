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
    public bool isBoss = false;
    public System.Action OnDiedCallback;

    [Header("Drop Xu")]
    public GameObject coinPrefab;
    public int minCoin = 1;
    public int maxCoin = 3;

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
        if (Map3LevelManager.Instance != null)
        {
            maxHP = Map3LevelManager.Instance.GetMap3HP(maxHP);
            damage = Map3LevelManager.Instance.GetMap3Damage(damage);
        }

        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        hasHurtParam = HasParam(anim, "Hurt", AnimatorControllerParameterType.Trigger);
        hasDieParam = HasParam(anim, "Die", AnimatorControllerParameterType.Trigger);

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Enemy"), LayerMask.NameToLayer("Player"));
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
        StartCoroutine(HitFlash());

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            if (hasHurtParam) anim.SetTrigger("Hurt");
        }
    }

    System.Collections.IEnumerator HitFlash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    [Header("Portal Dịch Chuyển (Cho Boss)")]
    public GameObject portalPrefab;

    protected virtual void Die()
    {
        isDead = true;

        if (hasDieParam) anim.SetTrigger("Die");
        if (rb != null) rb.linearVelocity = Vector2.zero;

        OnDiedCallback?.Invoke();
        DropCoins();

        if (isBoss)
        {
            if (portalPrefab != null)
            {
                // Sinh ra cổng dịch chuyển sau khi Boss chết
                Instantiate(portalPrefab, transform.position, Quaternion.identity);
                Debug.Log("Đã sinh ra cổng dịch chuyển!");
            }
            else if (Map3LevelManager.Instance != null)
            {
                // Dành riêng cho Map 3: Không có cổng thì phá đảo luôn
                Map3LevelManager.Instance.WinGame();
            }
        }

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
        Debug.Log($"{enemyName} đánh player {damage} dmg");
    }

    [Header("Drop Máu (Tỉ lệ 20%)")]
    public GameObject healthPotionPrefab;
    [Range(0f, 1f)]
    public float dropPotionChance = 0.2f;

    void DropCoins()
    {
        if (coinPrefab != null)
        {
            int amount = Random.Range(minCoin, maxCoin + 1);
            for (int i = 0; i < amount; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);
                Instantiate(coinPrefab, transform.position + offset, Quaternion.identity);
            }
        }

        // Drop Health Potion
        if (healthPotionPrefab != null && Random.value <= dropPotionChance)
        {
            Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);
            Instantiate(healthPotionPrefab, transform.position + offset, Quaternion.identity);
        }
    }

    protected bool HasParam(Animator a, string name, AnimatorControllerParameterType type)
    {
        if (a == null) return false;
        foreach (var p in a.parameters)
        {
            if (p.name == name && p.type == type) return true;
        }
        return false;
    }
}