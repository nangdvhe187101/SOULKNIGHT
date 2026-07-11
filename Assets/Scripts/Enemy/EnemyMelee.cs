using UnityEngine;

public class EnemyMelee : EnemyBase
{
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
        if (isDead) return; 

        if (player == null) return;

        float dist = DistanceToPlayer();
        FlipTowardPlayer();

        if (dist <= detectionRange)
        {
            if (dist > attackRange)
            {
                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = dir * moveSpeed;

                if (hasSpeedParam) anim.SetFloat("Speed", moveSpeed);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (hasSpeedParam) anim.SetFloat("Speed", 0f);

                if (attackTimer <= 0f)
                {
                    DealDamageToPlayer();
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
}