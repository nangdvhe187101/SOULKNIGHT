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

    protected int currentHP;
    protected float attackTimer;
    protected Transform player;
    protected Rigidbody2D rb;
    protected SpriteRenderer sr;
    protected bool isDead = false;

    protected virtual void Start()
    {
        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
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
        if (currentHP <= 0) Die();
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
        OnDiedCallback?.Invoke();  
        Destroy(gameObject, 0.1f);
    }

    protected float DistanceToPlayer()
    {
        if (player == null) return 999f;
        return Vector2.Distance(transform.position, player.position);
    }

    protected void FlipTowardPlayer()
    {
        if (player == null || sr == null) return;
        sr.flipX = player.position.x < transform.position.x;
    }

    protected void DealDamageToPlayer()
    {
        if (player == null) return;
        Debug.Log($"{enemyName} đánh player {damage} dmg");
    }
}
