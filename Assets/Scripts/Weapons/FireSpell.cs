using System.Collections.Generic;
using UnityEngine;

public class FireSpell : Weapon
{
    [SerializeField] private FireballOrbit fireballPrefab;
    [SerializeField] private AudioSource castAudioSource;
    [SerializeField, Min(0.1f)] private float orbitRadius = 3f;
    [SerializeField, Min(0.1f)] private float duration = 8f;
    [SerializeField, Min(0.1f)] private float cooldown = 8f;
    [SerializeField, Min(0f)] private float durationIncreasePerLevel = 0.5f;
    [SerializeField, Min(0f)] private float cooldownDecreasePerLevel = 0.5f;
    private readonly List<FireballOrbit> fireballs = new List<FireballOrbit>();

    public override string DisplayName => "Fire Spell";
    public int FireballCount => Mathf.Max(1, WeaponLevel);
    public bool IsPermanent => IsUnlocked && WeaponLevel >= MaxLevel;
    private int UpgradeCount => Mathf.Max(0, WeaponLevel - 1);
    public float Duration => duration + UpgradeCount * durationIncreasePerLevel;
    public float Cooldown
    {
        get
        {
            if (IsPermanent)
            {
                return 0f;
            }

            return Mathf.Max(0.5f, cooldown - UpgradeCount * cooldownDecreasePerLevel);
        }
    }
    protected override float AttackInterval => IsPermanent ? 0.1f : Duration + Cooldown;
    protected override float AttackProgressSpeed
    {
        get
        {
            float boostedCooldown = Cooldown / player.AttackSpeedMultiplier;
            return (Duration + Cooldown) / (Duration + boostedCooldown);
        }
    }

    public override void Attack()
    {
        if (!IsUnlocked || player == null || player.CurrentHealth <= 0 || fireballPrefab == null)
        {
            return;
        }

        fireballs.RemoveAll(fireball => fireball == null);

        if (IsPermanent && fireballs.Count == FireballCount)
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

        if (castAudioSource != null && castAudioSource.clip != null)
        {
            castAudioSource.PlayOneShot(castAudioSource.clip);
        }
    }

    public override void ResetUpgrades()
    {
        ClearFireballs();
        base.ResetUpgrades();
    }

    public override bool Upgrade()
    {
        if (!base.Upgrade())
        {
            return false;
        }

        if (IsPermanent && isActiveAndEnabled)
        {
            Attack();
        }

        return true;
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
