using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;

    public string ItemName
    {
        get { return itemName; }
    }

    public Sprite Icon
    {
        get { return icon; }
    }

    public virtual bool CanUseManually
    {
        get { return true; }
    }

    public abstract void Use(Player player);
}
