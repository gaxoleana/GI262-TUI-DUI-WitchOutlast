using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private bool spriteFacesRight = true;

    private Enemy enemy;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        enemy.Damaged += PlayHurt;
        enemy.MovementStopped += StopWalking;
    }

    private void OnDisable()
    {
        enemy.Damaged -= PlayHurt;
        enemy.MovementStopped -= StopWalking;
        StopWalking();
    }

    private void LateUpdate()
    {
        bool canAnimate = enemy.isActiveAndEnabled && enemy.CurrentHealth > 0 && Time.timeScale > 0f;
        Vector2 velocity = enemy.Velocity;
        animator.SetBool("isWalk", canAnimate && velocity.sqrMagnitude > 0.001f);

        if (!canAnimate)
        {
            return;
        }

        if (velocity.x > 0.01f)
        {
            spriteRenderer.flipX = !spriteFacesRight;
        }
        else if (velocity.x < -0.01f)
        {
            spriteRenderer.flipX = spriteFacesRight;
        }
    }

    private void PlayHurt()
    {
        animator.SetTrigger("isHurt");
    }

    private void StopWalking()
    {
        animator.SetBool("isWalk", false);
    }
}
