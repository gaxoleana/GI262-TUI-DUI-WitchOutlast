using UnityEngine;

public class EnemyTank : Enemy
{
    [SerializeField] private bool spriteFacesRight = true;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        ChasePlayer();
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

    protected override void OnDisable()
    {
        base.OnDisable();

        if (animator != null)
        {
            animator.SetBool("isWalk", false);
        }
    }
}
