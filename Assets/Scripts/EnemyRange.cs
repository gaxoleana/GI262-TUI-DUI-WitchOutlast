using UnityEngine;

public class EnemyRange : Enemy
{
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField, Min(0.1f)] private float retreatDistance = 5f;
    [SerializeField, Min(0.1f)] private float attackRange = 8f;
    [SerializeField, Min(0.1f)] private float attackInterval = 2f;
    private float attackTimer;

    private void FixedUpdate()
    {
        if (PlayerTarget == null)
        {
            StopMoving();
            return;
        }

        float distance = Vector2.Distance(transform.position, PlayerTarget.position);
        float shootingRange = Mathf.Max(retreatDistance, attackRange);

        if (distance < retreatDistance)
        {
            RetreatFromPlayer();
        }
        else if (distance > shootingRange)
        {
            ChasePlayer();
        }
        else
        {
            StopMoving();
        }

        attackTimer -= Time.fixedDeltaTime;

        if (distance <= shootingRange && attackTimer <= 0f && projectilePrefab != null)
        {
            Vector2 direction = PlayerTarget.position - transform.position;
            EnemyProjectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.Initialize(direction, Damage);
            attackTimer = attackInterval;
        }
    }
}
