using UnityEngine;

public class KeyItem : Item
{
    [SerializeField, Min(1)] private int keyId = 1;

    public int KeyId
    {
        get { return keyId; }
    }

    public override bool CanUseManually
    {
        get { return false; }
    }

    public override void Use(Player player)
    {
    }
}
