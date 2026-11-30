using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D), typeof(BuffManager))]
public class Player : MonoBehaviour
{
    public event System.Action LeveledUp;
    public event System.Action Damaged;
    public event System.Action MovementStopped;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int baseHealth = 100;
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private float invulnerabilityDuration = 0.5f;
    [SerializeField] private List<Weapon> weapons = new List<Weapon>();
    [SerializeField, Min(1)] private int baseExpRequired = 100;
    [SerializeField, Min(0)] private int expIncreasePerLevel = 50;

    private int level = 1;
    private int currentExp;
    private int expRequired;

    private InputAction moveAction;
    private Rigidbody2D playerBody;
    private Vector2 moveDirection;
    private bool movementEnabled;
    private float nextDamageTime;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => baseHealth;
    public int Level => level;
    public int CurrentExp => currentExp;
    public int ExpRequired => expRequired;
    public BuffManager Buffs { get; private set; }
    public float AttackSpeedMultiplier => Buffs.AttackSpeedMultiplier;
    public bool IsWalking => isActiveAndEnabled && movementEnabled && moveDirection.sqrMagnitude > 0.001f;

    private void Awake()
    {
        currentHealth = baseHealth;
        Buffs = GetComponent<BuffManager>();
        ResetProgression();
        playerBody = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        playerBody.linearVelocity = Vector2.zero;
        MovementStopped?.Invoke();
    }

    private void Update()
    {
        Vector2 inputDirection = moveAction.ReadValue<Vector2>();
        moveDirection = Vector2.ClampMagnitude(inputDirection, 1f);
    }

    private void FixedUpdate()
    {
        if (movementEnabled)
        {
            Vector2 moveVelocity = moveDirection * moveSpeed * Buffs.SpeedMultiplier;
            playerBody.linearVelocity = moveVelocity;
        }
        else
        {
            playerBody.linearVelocity = Vector2.zero;
        }
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
        {
            playerBody.linearVelocity = Vector2.zero;
            MovementStopped?.Invoke();
        }
    }

    public void SetWeaponsEnabled(bool weaponsEnabled)
    {
        foreach (Weapon weapon in weapons)
        {
            if (weapon != null)
            {
                weapon.enabled = weaponsEnabled;
            }
        }
    }

    public void ResetWeapons()
    {
        foreach (Weapon weapon in weapons)
        {
            if (weapon != null)
            {
                weapon.ResetUpgrades();
            }
        }
    }

    public void ResetProgression()
    {
        Buffs.ClearBuffs();
        level = 1;
        currentExp = 0;
        expRequired = Mathf.Max(1, baseExpRequired);
    }

    public void GainExp(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
        {
            return;
        }

        currentExp += amount;

        while (currentExp >= expRequired)
        {
            currentExp -= expRequired;
            level++;
            expRequired += Mathf.Max(0, expIncreasePerLevel);

            LeveledUp?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Min(baseHealth, currentHealth + amount);
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0 || Time.time < nextDamageTime)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        nextDamageTime = Time.time + invulnerabilityDuration;

        Damaged?.Invoke();

        if (currentHealth == 0)
        {
            Buffs.ClearBuffs();
            SetMovementEnabled(false);
            SetWeaponsEnabled(false);
        }
    }
}
