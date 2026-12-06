using UnityEngine;

[DisallowMultipleComponent]
public class ItemCompass : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SpriteRenderer compassSprite;
    [SerializeField, Min(0.05f)] private float refreshInterval = 0.25f;

    private ItemPickup target;
    private float refreshTimer;

    private void OnEnable()
    {
        refreshTimer = 0f;
        compassSprite.enabled = false;
    }

    private void OnDisable()
    {
        compassSprite.enabled = false;
    }

    private void LateUpdate()
    {
        if (!gameManager.IsRunning || player.CurrentHealth <= 0)
        {
            compassSprite.enabled = false;
            refreshTimer = 0f;
            return;
        }

        refreshTimer -= Time.deltaTime;

        if (refreshTimer <= 0f || (target != null && !CanPointTo(target)))
        {
            target = FindNearestItem();
            refreshTimer = refreshInterval;
        }

        compassSprite.enabled = target != null;

        if (target == null)
        {
            return;
        }

        Vector2 direction = target.transform.position - player.transform.position;
        float angle = Vector2.SignedAngle(Vector2.up, direction);
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private ItemPickup FindNearestItem()
    {
        ItemPickup nearestItem = null;
        float nearestDistance = float.PositiveInfinity;

        foreach (ItemPickup item in FindObjectsByType<ItemPickup>(FindObjectsInactive.Exclude))
        {
            if (!CanPointTo(item))
            {
                continue;
            }

            float distance = ((Vector2)(item.transform.position - player.transform.position)).sqrMagnitude;

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestItem = item;
            }
        }

        return nearestItem;
    }

    private bool CanPointTo(ItemPickup item)
    {
        return item.isActiveAndEnabled && !item.IsCollected && item.GetComponent<KeyItem>() == null;
    }
}
