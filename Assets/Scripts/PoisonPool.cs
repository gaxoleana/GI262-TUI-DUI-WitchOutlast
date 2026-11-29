using System.Collections.Generic;
using UnityEngine;

public class PoisonPool : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float tickInterval = 1f;
    private AcidSpit owner;
    private int damage;
    private float radius;
    private float remainingTime;
    private float tickTimer;
    private readonly HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    public void Initialize(AcidSpit weapon, int tickDamage, float areaRadius, float duration)
    {
        owner = weapon;
        damage = tickDamage;
        radius = areaRadius;
        remainingTime = duration;
        tickTimer = 0f;
        transform.localScale = Vector3.one * radius * 2f;
    }

    private void Update()
    {
        if (owner == null || !owner.isActiveAndEnabled)
        {
            Destroy(gameObject);
            return;
        }

        if (Time.timeScale <= 0f)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        tickTimer -= Time.deltaTime;

        if (tickTimer > 0f)
        {
            return;
        }

        tickTimer += Mathf.Max(0.1f, tickInterval);
        hitEnemies.Clear();
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius, LayerMask.GetMask("Enemy"));

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponentInParent<Enemy>();

            if (enemy != null && enemy.isActiveAndEnabled && enemy.CurrentHealth > 0 && hitEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}
