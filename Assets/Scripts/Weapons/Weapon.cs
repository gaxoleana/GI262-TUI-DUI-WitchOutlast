using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected int baseDamage = 25;
    [SerializeField, Min(0.01f)] private float attackSpeed = 1f;
    [SerializeField, Min(1)] private int maxLevel = 8;
    [SerializeField, Min(0)] private int damageIncreasePerLevel = 5;
    [SerializeField, Min(0f)] private float attackSpeedIncreasePerLevel = 0.15f;
    [SerializeField] private bool unlockedAtStart = true;

    protected Player player;
    private float attackTimer;
    private int weaponLevel = 1;
    private int startingDamage;
    private float startingAttackSpeed;

    public abstract string DisplayName { get; }

    public bool IsUnlocked => weaponLevel > 0;

    protected virtual float AttackInterval => 1f / Mathf.Max(0.01f, attackSpeed);

    protected virtual float AttackProgressSpeed => player.AttackSpeedMultiplier;

    public int WeaponLevel => weaponLevel;

    public int MaxLevel => Mathf.Max(1, maxLevel);

    public int Damage => baseDamage;

    public float AttackSpeed => attackSpeed;

    public bool CanUpgrade => weaponLevel < MaxLevel;

    protected void Awake()
    {
        player = GetComponentInParent<Player>();
        startingDamage = baseDamage;
        startingAttackSpeed = attackSpeed;
        ResetUpgrades();
    }

    protected void OnEnable()
    {
        attackTimer = 0f;
    }

    protected void Update()
    {
        if (Time.timeScale <= 0f || !IsUnlocked || player == null || player.CurrentHealth <= 0 || attackSpeed <= 0f)
        {
            return;
        }

        attackTimer -= Time.deltaTime * AttackProgressSpeed;

        if (attackTimer <= 0f)
        {
            Attack();
            attackTimer = AttackInterval;
        }
    }

    public virtual bool Upgrade()
    {
        if (!CanUpgrade)
        {
            return false;
        }

        if (!IsUnlocked)
        {
            weaponLevel = 1;
            attackTimer = 0f;
            return true;
        }

        baseDamage += Mathf.Max(0, damageIncreasePerLevel);
        attackSpeed += Mathf.Max(0f, attackSpeedIncreasePerLevel);
        weaponLevel++;
        attackTimer = Mathf.Min(attackTimer, AttackInterval);
        return true;
    }

    public virtual void ResetUpgrades()
    {
        weaponLevel = unlockedAtStart ? 1 : 0;
        baseDamage = startingDamage;
        attackSpeed = startingAttackSpeed;
        attackTimer = 0f;
    }

    public abstract void Attack();
}
