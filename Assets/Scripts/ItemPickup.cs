using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    private bool collected;

    public bool IsCollected
    {
        get { return collected; }
    }

    public float WorldRadius
    {
        get
        {
            float scale = Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y));
            return GetComponent<CircleCollider2D>().radius * scale;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (collected || itemData == null)
        {
            return;
        }

        Inventory inventory = other.GetComponentInParent<Inventory>();

        if (inventory == null || !inventory.TryAdd(itemData))
        {
            return;
        }

        collected = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
