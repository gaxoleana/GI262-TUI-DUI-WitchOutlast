using System.Collections.Generic;
using UnityEngine;

public class FireSpell : Weapon
{
    [SerializeField] private FireballOrbit fireballPrefab;
    [SerializeField, Min(0.1f)] private float orbitRadius = 3f;
    [SerializeField, Min(0.1f)] private float duration = 8f;
    [SerializeField, Min(0.1f)] private float cooldown = 8f;
    [SerializeField, Min(0f)] private float durationIncreasePerLevel = 0.5f;
    [SerializeField, Min(0f)] private float cooldownDecreasePerLevel = 0.5f;
    private readonly List<FireballOrbit> fireballs = new List<FireballOrbit>();

    public override string DisplayName { get { return "Fire Spell"; } }
    public int FireballCount { get { return Mathf.Max(1, WeaponLevel); } }
    public float Duration { get { return duration + Mathf.Max(0, WeaponLevel - 1) * durationIncreasePerLevel; } }
    public float Cooldown { get { return Mathf.Max(0.5f, cooldown - Mathf.Max(0, WeaponLevel - 1) * cooldownDecreasePerLevel); } }
    protected override float AttackInterval { get { return Duration + Cooldown; } }

    public override void Attack()
    {
        if (!IsUnlocked || player == null || player.CurrentHealth <= 0 || fireballPrefab == null)
        {
            return;
        }

        ClearFireballs();

        for (int i = 0; i < FireballCount; i++)
        {
            float angle = 360f * i / FireballCount;
            FireballOrbit fireball = Instantiate(fireballPrefab, transform);
            fireball.Initialize(this, player.transform, angle, orbitRadius, Duration, Damage);
            fireballs.Add(fireball);
        }
    }

    public override string GetUpgradeDescription()
    {
        int nextLevel = Mathf.Min(MaxLevel, WeaponLevel + 1);
        float nextDuration = duration + Mathf.Max(0, nextLevel - 1) * durationIncreasePerLevel;
        float nextCooldown = Mathf.Max(0.5f, cooldown - Mathf.Max(0, nextLevel - 1) * cooldownDecreasePerLevel);
        return "Damage: " + Damage + " -> " + NextDamage
            + "\nFireballs: " + (IsUnlocked ? FireballCount : 0) + " -> " + Mathf.Max(1, nextLevel)
            + "\nDuration: " + Duration.ToString("0.0") + " -> " + nextDuration.ToString("0.0") + "s"
            + " | Cooldown: " + Cooldown.ToString("0.0") + " -> " + nextCooldown.ToString("0.0") + "s";
    }

    public override void ResetUpgrades()
    {
        ClearFireballs();
        base.ResetUpgrades();
    }

    private void OnDisable()
    {
        ClearFireballs();
    }

    private void ClearFireballs()
    {
        foreach (FireballOrbit fireball in fireballs)
        {
            if (fireball != null)
            {
                fireball.gameObject.SetActive(false);
                Destroy(fireball.gameObject);
            }
        }

        fireballs.Clear();
    }
}
