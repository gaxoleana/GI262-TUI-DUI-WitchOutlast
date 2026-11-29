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

    public bool IsUnlocked
    {
        get { return weaponLevel > 0; }
    }

    protected virtual float AttackInterval
    {
        get { return 1f / Mathf.Max(0.01f, attackSpeed); }
    }

    public int WeaponLevel
    {
        get { return weaponLevel; }
    }

    public int MaxLevel
    {
        get { return Mathf.Max(1, maxLevel); }
    }

    public int Damage
    {
        get { return baseDamage; }
    }

    public float AttackSpeed
    {
        get { return attackSpeed; }
    }

    public bool CanUpgrade
    {
        get { return weaponLevel < MaxLevel; }
    }

    public int NextDamage
    {
        get
        {
            if (!CanUpgrade || !IsUnlocked)
            {
                return baseDamage;
            }

            return baseDamage + Mathf.Max(0, damageIncreasePerLevel);
        }
    }

    public float NextAttackSpeed
    {
        get
        {
            if (!CanUpgrade || !IsUnlocked)
            {
                return attackSpeed;
            }

            return attackSpeed + Mathf.Max(0f, attackSpeedIncreasePerLevel);
        }
    }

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

        attackTimer -= Time.deltaTime;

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

        baseDamage = NextDamage;
        attackSpeed = NextAttackSpeed;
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

    public virtual string GetUpgradeDescription()
    {
        return "Damage: " + Damage + " -> " + NextDamage
            + "\nFire rate: " + AttackSpeed.ToString("0.00") + " -> "
            + NextAttackSpeed.ToString("0.00") + " shots/s";
    }

    public abstract void Attack();
}
