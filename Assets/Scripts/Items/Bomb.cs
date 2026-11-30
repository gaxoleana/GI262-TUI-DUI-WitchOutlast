using System.Collections.Generic;
using UnityEngine;

public class Bomb : Item
{
    [SerializeField, Min(1)] private int damage = 100;
    [SerializeField, Min(0.1f)] private float radius = 3f;

    public override void Use(Player player)
    {
        Vector2 position = player.transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, radius);
        HashSet<Enemy> damagedEnemies = new HashSet<Enemy>();

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponentInParent<Enemy>();

            if (enemy == null || !enemy.isActiveAndEnabled || enemy.CurrentHealth <= 0)
            {
                continue;
            }

            if (damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
            }
        }

        GameObject effect = new GameObject("Bomb Explosion");
        effect.AddComponent<BombExplosion>().Show(position, radius);
    }
}
