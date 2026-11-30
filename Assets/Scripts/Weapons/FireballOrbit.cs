using System.Collections.Generic;
using UnityEngine;

public class FireballOrbit : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float hitRadius = 0.35f;
    [SerializeField, Min(0.1f)] private float hitInterval = 0.5f;
    [SerializeField] private float angularSpeed = 180f;
    private FireSpell owner;
    private Transform target;
    private float angle;
    private float radius;
    private float remainingTime;
    private int damage;
    private readonly Dictionary<Enemy, float> nextHitTimes = new Dictionary<Enemy, float>();
    private readonly List<Enemy> expiredHitEnemies = new List<Enemy>();
    private float cleanupTimer;

    public void Initialize(FireSpell weapon, Transform center, float startingAngle, float orbitRadius, float duration, int hitDamage)
    {
        owner = weapon;
        target = center;
        angle = startingAngle;
        radius = orbitRadius;
        remainingTime = duration;
        damage = hitDamage;
        UpdatePosition();
    }

    private void Update()
    {
        if (owner == null || !owner.isActiveAndEnabled || target == null)
        {
            Destroy(gameObject);
            return;
        }

        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (!owner.IsPermanent)
        {
            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0f)
            {
                Destroy(gameObject);
                return;
            }
        }

        angle += angularSpeed * Time.deltaTime;
        UpdatePosition();
        ClearExpiredHitTimes();
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius, LayerMask.GetMask("Enemy"));

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponentInParent<Enemy>();

            if (enemy == null || !enemy.isActiveAndEnabled || enemy.CurrentHealth <= 0)
            {
                continue;
            }

            if (nextHitTimes.TryGetValue(enemy, out float nextHitTime) && Time.time < nextHitTime)
            {
                continue;
            }

            nextHitTimes[enemy] = Time.time + hitInterval;
            enemy.TakeDamage(damage);
        }
    }

    private void UpdatePosition()
    {
        float radians = angle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * radius;
        transform.position = target.position + offset;
    }

    private void ClearExpiredHitTimes()
    {
        cleanupTimer -= Time.deltaTime;

        if (cleanupTimer > 0f)
        {
            return;
        }

        cleanupTimer = 1f;
        expiredHitEnemies.Clear();

        foreach (KeyValuePair<Enemy, float> hit in nextHitTimes)
        {
            if (Time.time >= hit.Value)
            {
                expiredHitEnemies.Add(hit.Key);
            }
        }

        foreach (Enemy enemy in expiredHitEnemies)
        {
            nextHitTimes.Remove(enemy);
        }

        expiredHitEnemies.Clear();
    }
}
