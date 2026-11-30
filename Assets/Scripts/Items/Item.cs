using UnityEngine;

public abstract class Item : MonoBehaviour
{
    [SerializeField] private string itemName;
    private Inventory owner;

    public bool IsStored
    {
        get { return owner != null; }
    }

    public void Store(Inventory inventory)
    {
        owner = inventory;
        transform.SetParent(inventory.transform, false);
        transform.localPosition = Vector3.zero;
        gameObject.SetActive(false);
    }

    public string ItemName
    {
        get { return itemName; }
    }

    public Sprite Icon
    {
        get
        {
            SpriteRenderer itemRenderer = GetComponentInChildren<SpriteRenderer>(true);
            return itemRenderer != null ? itemRenderer.sprite : null;
        }
    }

    public virtual bool CanUseManually
    {
        get { return true; }
    }

    public abstract void Use(Player player);
}
