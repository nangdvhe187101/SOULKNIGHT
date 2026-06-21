using UnityEngine;

public class EnemyRanged : EnemyBase
{
    [Header("Ranged")]
    public GameObject bulletPrefab;
    public float keepDistance = 4f;
    public float bulletSpeed = 5f;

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
            }
            else if (dist > keepDistance + 1f)
            {
                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = dir * (moveSpeed * 0.5f);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (attackTimer <= 0f)
                {
                    Shoot();
                    attackTimer = attackCooldown;
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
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