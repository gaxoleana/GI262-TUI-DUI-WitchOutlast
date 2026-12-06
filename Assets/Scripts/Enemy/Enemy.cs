using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class Enemy : MonoBehaviour
{
    public static event System.Action Killed;
    public event System.Action Damaged;
    public event System.Action MovementStopped;

    public Vector2 Velocity => enemyBody.linearVelocity;

    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private int baseHealth = 100;
    [SerializeField] private int currentHealth = 100;
    [SerializeField] private int baseDamage = 4;
    [SerializeField] private ExpOrb expOrbPrefab;

    public int CurrentHealth => currentHealth;

    protected Rigidbody2D enemyBody;
    private int currentDamage;
    private CircleCollider2D bodyCollider;

    protected Transform PlayerTarget => player;

    public virtual float HealthMultiplier => 1f;

    public int BaseHealth => baseHealth;

    public int BaseDamage => baseDamage;

    public int Damage => currentDamage;

    protected virtual void Awake()
    {
        currentHealth = Mathf.Max(1, Mathf.CeilToInt(baseHealth * HealthMultiplier));
        currentDamage = baseDamage;
        enemyBody = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<CircleCollider2D>();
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

        if (EnemyPathfinding.Instance != null)
        {
            enemyBody.linearVelocity = EnemyPathfinding.Instance.GetDirection(enemyPosition, NavigationRadius, moveDistance) * moveSpeed;
            return;
        }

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

        if (EnemyPathfinding.Instance != null)
        {
            enemyBody.linearVelocity = EnemyPathfinding.Instance.GetRetreatDirection(enemyBody.position,
                NavigationRadius, moveSpeed * Time.fixedDeltaTime) * moveSpeed;
            return;
        }

        Vector2 direction = enemyBody.position - (Vector2)player.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector2.right;
        }

        enemyBody.linearVelocity = direction.normalized * moveSpeed;
    }

    private float NavigationRadius
    {
        get
        {
            Vector3 scale = transform.lossyScale;
            float radius = bodyCollider != null ? bodyCollider.radius : 0.5f;
            return radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        }
    }

    protected void StopMoving()
    {
        enemyBody.linearVelocity = Vector2.zero;
    }

    protected virtual void OnDisable()
    {
        enemyBody.linearVelocity = Vector2.zero;

        MovementStopped?.Invoke();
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

        if (currentHealth > 0)
        {
            Damaged?.Invoke();
        }

        if (currentHealth == 0)
        {
            enemyBody.linearVelocity = Vector2.zero;
            MovementStopped?.Invoke();

            if (expOrbPrefab != null)
            {
                Instantiate(expOrbPrefab, transform.position, Quaternion.identity);
            }

            Killed?.Invoke();

            Destroy(gameObject);
        }
    }
}
