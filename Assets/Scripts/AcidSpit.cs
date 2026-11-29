using System.Collections.Generic;
using UnityEngine;

public class AcidSpit : Weapon
{
    [SerializeField] private PoisonPool poisonPrefab;
    [SerializeField] private AcidGlob globPrefab;
    [SerializeField] private SpriteRenderer floor;
    [SerializeField, Min(0.1f)] private float throwRadius = 6f;
    [SerializeField, Min(0.1f)] private float poisonRadius = 1.25f;
    [SerializeField, Min(0.1f)] private float duration = 5f;
    [SerializeField, Min(0.1f)] private float attackInterval = 3f;
    private readonly List<PoisonPool> pools = new List<PoisonPool>();
    private readonly List<AcidGlob> globs = new List<AcidGlob>();

    public override string DisplayName { get { return "Acid Spit"; } }
    public int PoisonCount { get { return Mathf.Max(1, WeaponLevel); } }
    protected override float AttackInterval { get { return Mathf.Max(0.1f, attackInterval); } }

    public override void Attack()
    {
        if (!IsUnlocked || player == null || player.CurrentHealth <= 0 || poisonPrefab == null || globPrefab == null)
        {
            return;
        }

        pools.RemoveAll(pool => pool == null);
        globs.RemoveAll(glob => glob == null);

        for (int i = 0; i < PoisonCount; i++)
        {
            if (!TrySelectPosition(out Vector2 position))
            {
                continue;
            }

            AcidGlob glob = Instantiate(globPrefab, player.transform.position, Quaternion.identity);
            glob.Initialize(this, position, Damage, poisonRadius, duration);
            globs.Add(glob);
        }
    }

    public void CreatePool(Vector2 position, int damage, float radius, float poolDuration)
    {
        if (!isActiveAndEnabled || player == null || player.CurrentHealth <= 0)
        {
            return;
        }

        PoisonPool pool = Instantiate(poisonPrefab, position, Quaternion.identity);
        pool.Initialize(this, damage, radius, poolDuration);
        pools.Add(pool);
    }

    private bool TrySelectPosition(out Vector2 position)
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            position = (Vector2)player.transform.position + Random.insideUnitCircle * throwRadius;

            if (floor != null)
            {
                Bounds bounds = floor.bounds;

                if (bounds.size.x <= poisonRadius * 2f || bounds.size.y <= poisonRadius * 2f)
                {
                    break;
                }

                position.x = Mathf.Clamp(position.x, bounds.min.x + poisonRadius, bounds.max.x - poisonRadius);
                position.y = Mathf.Clamp(position.y, bounds.min.y + poisonRadius, bounds.max.y - poisonRadius);
            }

            if (Physics2D.OverlapCircle(position, poisonRadius, LayerMask.GetMask("Wall")) == null)
            {
                return true;
            }
        }

        position = Vector2.zero;
        return false;
    }

    public override string GetUpgradeDescription()
    {
        int nextCount = Mathf.Max(1, Mathf.Min(MaxLevel, WeaponLevel + 1));
        return "Damage per tick: " + Damage + " -> " + NextDamage
            + "\nPoison pools: " + (IsUnlocked ? PoisonCount : 0) + " -> " + nextCount
            + "\nLasts " + duration.ToString("0.0") + "s | Throws every " + attackInterval.ToString("0.0") + "s";
    }

    public override void ResetUpgrades()
    {
        ClearPools();
        base.ResetUpgrades();
    }

    private void OnDisable()
    {
        ClearPools();
    }

    private void ClearPools()
    {
        foreach (AcidGlob glob in globs)
        {
            if (glob != null)
            {
                glob.gameObject.SetActive(false);
                Destroy(glob.gameObject);
            }
        }

        globs.Clear();

        foreach (PoisonPool pool in pools)
        {
            if (pool != null)
            {
                pool.gameObject.SetActive(false);
                Destroy(pool.gameObject);
            }
        }

        pools.Clear();
    }
}
