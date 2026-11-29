using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float moveSpeed = 4f;
    [SerializeField, Min(0.1f)] private float lifeTime = 6f;
    private Rigidbody2D projectileBody;
    private int damage;
    private bool isFinished;

    private void Awake()
    {
        projectileBody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(Vector2 direction, int projectileDamage)
    {
        damage = projectileDamage;
        projectileBody.linearVelocity = direction.normalized * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || isFinished)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();

        if (player != null)
        {
            player.TakeDamage(damage);
            Finish();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Finish();
        }
    }

    private void Finish()
    {
        isFinished = true;
        projectileBody.linearVelocity = Vector2.zero;
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        projectileBody.linearVelocity = Vector2.zero;
    }
}
