using UnityEngine;

public abstract class Item : MonoBehaviour
{
    [SerializeField] private string itemName;
    private Inventory owner;

    public bool IsStored => owner != null;

    public void Store(Inventory inventory)
    {
        owner = inventory;
        transform.SetParent(inventory.transform, false);
        transform.localPosition = Vector3.zero;
        gameObject.SetActive(false);
    }

    public string ItemName => itemName;

    public Sprite Icon
    {
        get
        {
            SpriteRenderer itemRenderer = GetComponentInChildren<SpriteRenderer>(true);
            return itemRenderer != null ? itemRenderer.sprite : null;
        }
    }

    public virtual bool CanUseManually => true;

    public abstract void Use(Player player);
}
