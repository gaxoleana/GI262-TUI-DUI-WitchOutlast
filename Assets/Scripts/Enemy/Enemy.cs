using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class Enemy : MonoBehaviour
{
    public static event System.Action Killed;

    [SerializeField] private bool spriteFacesRight = true;
    private Animator animator;
    private SpriteRenderer spriteRenderer;


    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private int baseHealth = 100;
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private int baseDamage = 4;
    [SerializeField] private ExpOrb expOrbPrefab;

    public int CurrentHealth
    {
        get
        {
            return currentHealth;
        }
    }

    protected Rigidbody2D enemyBody;
    private int currentDamage;

    protected Transform PlayerTarget
    {
        get { return player; }
    }

    public virtual float HealthMultiplier
    {
        get { return 1f; }
    }

    public int BaseHealth
    {
        get { return baseHealth; }
    }

    public int BaseDamage
    {
        get { return baseDamage; }
    }

    public int Damage
    {
        get { return currentDamage; }
    }

    protected virtual void Awake()
    {
        currentHealth = Mathf.Max(1, Mathf.CeilToInt(baseHealth * HealthMultiplier));
        currentDamage = baseDamage;
        enemyBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Transform playerTarget, int health, int damage)
    {
        player = playerTarget;
        currentHealth = Mathf.Max(1, health);
        currentDamage = Mathf.Max(0, damage);
    }

    protected void ChasePlayer()
    {
        if (player == null)
        {
            enemyBody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 enemyPosition = enemyBody.position;
        Vector2 playerPosition = player.position;
        float moveDistance = moveSpeed * Time.fixedDeltaTime;

        Vector2 nextPosition = Vector2.MoveTowards(enemyPosition, playerPosition, moveDistance);
        Vector2 movement = nextPosition - enemyPosition;

        enemyBody.linearVelocity = movement / Time.fixedDeltaTime;
    }

    protected void RetreatFromPlayer()
    {
        if (player == null)
        {
            StopMoving();
            return;
        }

        Vector2 direction = enemyBody.position - (Vector2)player.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector2.right;
        }

        enemyBody.linearVelocity = direction.normalized * moveSpeed;
    }

    protected void StopMoving()
    {
        enemyBody.linearVelocity = Vector2.zero;
    }

    private void LateUpdate()
    {
        UpdateFacingDirection();

        if (animator != null)
        {
            bool isWalking = CurrentHealth > 0 && Time.timeScale > 0f
                && enemyBody.linearVelocity.sqrMagnitude > 0.001f;
            animator.SetBool("isWalk", isWalking);
        }
    }

    private void UpdateFacingDirection()
    {
        if (spriteRenderer == null || CurrentHealth <= 0 || Time.timeScale <= 0f)
        {
            return;
        }

        float horizontalSpeed = enemyBody.linearVelocity.x;

        if (horizontalSpeed > 0.01f)
        {
            spriteRenderer.flipX = !spriteFacesRight;
        }
        else if (horizontalSpeed < -0.01f)
        {
            spriteRenderer.flipX = spriteFacesRight;
        }
    }

    protected virtual void OnDisable()
    {
        enemyBody.linearVelocity = Vector2.zero;

        if (animator != null)
        {
            animator.SetBool("isWalk", false);
        }
    }

    protected void OnTriggerStay2D(Collider2D other)
    {
        if (!isActiveAndEnabled || currentHealth <= 0)
        {
            return;
        }

        Player touchedPlayer = other.GetComponent<Player>();

        if (touchedPlayer != null)
        {
            touchedPlayer.TakeDamage(currentDamage);
        }
    }

    public virtual void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (animator != null && currentHealth > 0)
        {
            animator.SetTrigger("isHurt");
        }

        if (currentHealth == 0)
        {
            enemyBody.linearVelocity = Vector2.zero;

            if (expOrbPrefab != null)
            {
                Instantiate(expOrbPrefab, transform.position, Quaternion.identity);
            }

            if (Killed != null)
            {
                Killed.Invoke();
            }

            Destroy(gameObject);
        }
    }
}
