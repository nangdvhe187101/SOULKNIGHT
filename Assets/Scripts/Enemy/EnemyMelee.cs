using UnityEngine;

public class EnemyMelee : EnemyBase
{
    protected override void Update()
    {
        base.Update();
        if (isDead || player == null) return;

        float dist = DistanceToPlayer();
        FlipTowardPlayer();

        if (dist <= detectionRange)
        {
            if (dist > attackRange)
            {
                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = dir * moveSpeed;
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (attackTimer <= 0f)
                {
                    DealDamageToPlayer();
                    attackTimer = attackCooldown;
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
