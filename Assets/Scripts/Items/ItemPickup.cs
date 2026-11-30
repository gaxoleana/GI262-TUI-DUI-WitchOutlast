using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class ItemPickup : MonoBehaviour
{
    [SerializeField] private Item item;

    private void Awake()
    {
        if (item == null)
        {
            item = GetComponent<Item>();
        }
    }

    public bool IsCollected
    {
        get { return item != null && item.IsStored; }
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
        if (IsCollected || item == null)
        {
            return;
        }

        Inventory inventory = other.GetComponentInParent<Inventory>();

        if (inventory == null)
        {
            return;
        }

        inventory.TryAdd(item);
    }
}
