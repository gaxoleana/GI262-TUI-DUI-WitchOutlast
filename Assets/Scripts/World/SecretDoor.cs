using UnityEngine;

public class SecretDoor : MonoBehaviour
{
    [SerializeField, Min(1)] private int requiredKeyId = 1;
    [SerializeField] private Collider2D blockingCollider;
    [SerializeField] private Collider2D interactionTrigger;
    [SerializeField] private SpriteRenderer doorRenderer;
    private bool isOpen;

    public bool IsOpen => isOpen;

    private void OnTriggerStay2D(Collider2D other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player != null)
        {
            TryOpen(player);
        }
    }

    public bool TryOpen(Player player)
    {
        if (isOpen || !isActiveAndEnabled || player == null || blockingCollider == null)
        {
            return false;
        }

        Inventory inventory = player.GetComponent<Inventory>();

        if (inventory == null || !inventory.TryConsumeKey(requiredKeyId))
        {
            return false;
        }

        isOpen = true;
        blockingCollider.enabled = false;

        if (interactionTrigger != null)
        {
            interactionTrigger.enabled = false;
        }

        if (doorRenderer != null)
        {
            doorRenderer.enabled = false;
        }

        if (EnemyPathfinding.Instance != null)
        {
            EnemyPathfinding.Instance.RebuildGrid();
        }

        return true;
    }
}
