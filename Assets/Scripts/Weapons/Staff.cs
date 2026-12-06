using UnityEngine;

public class Staff : Weapon
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private AudioSource shootAudioSource;

    public override string DisplayName => "Staff";

    public int PierceCount => GetPierceCount(WeaponLevel);

    private int GetPierceCount(int level)
    {
        if (level >= 8)
        {
            return 2;
        }

        if (level >= 4)
        {
            return 1;
        }

        return 0;
    }

    public override void Attack()
    {
        if (!IsUnlocked || player == null || player.CurrentHealth <= 0 || projectilePrefab == null)
        {
            return;
        }

        Enemy target = FindNearestEnemy();

        if (target == null)
        {
            return;
        }

        Vector2 shootDirection = target.transform.position - transform.position;

        if (shootDirection == Vector2.zero)
        {
            shootDirection = Vector2.right;
        }

        Projectile projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        projectile.Initialize(shootDirection, baseDamage, PierceCount);

        if (shootAudioSource != null && shootAudioSource.clip != null)
        {
            shootAudioSource.PlayOneShot(shootAudioSource.clip);
        }
    }

    private Enemy FindNearestEnemy()
    {
        Camera gameCamera = Camera.main;

        if (gameCamera == null)
        {
            return null;
        }

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);
        Enemy nearestEnemy = null;
        float nearestDistance = float.PositiveInfinity;

        foreach (Enemy enemy in enemies)
        {
            if (!enemy.isActiveAndEnabled || enemy.CurrentHealth <= 0 || !IsOnScreen(enemy, gameCamera))
            {
                continue;
            }

            float distanceToEnemy = Vector2.Distance(player.transform.position, enemy.transform.position);

            if (distanceToEnemy < nearestDistance)
            {
                nearestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private bool IsOnScreen(Enemy enemy, Camera gameCamera)
    {
        Vector3 position = gameCamera.WorldToViewportPoint(enemy.transform.position);
        return position.z > 0f && position.x >= 0f && position.x <= 1f
            && position.y >= 0f && position.y <= 1f;
    }
}
