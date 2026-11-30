using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Player), typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    private Player player;
    private Animator animator;

    private void Awake()
    {
        player = GetComponent<Player>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        player.Damaged += PlayHurt;
        player.MovementStopped += StopWalking;
    }

    private void OnDisable()
    {
        player.Damaged -= PlayHurt;
        player.MovementStopped -= StopWalking;
        StopWalking();
    }

    private void Update()
    {
        animator.SetBool("isWalk", player.IsWalking);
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
