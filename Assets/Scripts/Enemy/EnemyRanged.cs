using UnityEngine;

public class EnemyRanged : EnemyBase
{
    [Header("Ranged")]
    public GameObject bulletPrefab;
    public float keepDistance = 4f;
    public float bulletSpeed = 5f;

    private bool hasSpeedParam;
    private bool hasAttackParam;

    protected override void Start()
    {
        base.Start();

        hasSpeedParam = HasParam(anim, "Speed", AnimatorControllerParameterType.Float);
        hasAttackParam = HasParam(anim, "attack", AnimatorControllerParameterType.Trigger);
    }

    protected override void Update()
    {
        base.Update();
        if (isDead || player == null) return;

        float dist = DistanceToPlayer();
        FlipTowardPlayer();

        if (dist <= detectionRange)
        {
            if (dist < keepDistance)
            {
                Vector2 dir = (transform.position - player.position).normalized;
                rb.linearVelocity = dir * moveSpeed;

                if (hasSpeedParam) anim.SetFloat("Speed", moveSpeed);
            }
            else if (dist > keepDistance + 1f)
            {
                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = dir * (moveSpeed * 0.5f);

                if (hasSpeedParam) anim.SetFloat("Speed", moveSpeed * 0.5f);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (hasSpeedParam) anim.SetFloat("Speed", 0f);

                if (attackTimer <= 0f)
                {
                    Shoot();
                    if (hasAttackParam) anim.SetTrigger("attack");
                    attackTimer = attackCooldown;
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (hasSpeedParam) anim.SetFloat("Speed", 0f);
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;
        Vector2 dir = (player.position - transform.position).normalized;
        var bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = dir * bulletSpeed;
    }
}