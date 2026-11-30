using UnityEngine;

public class KeyItem : Item
{
    [SerializeField, Min(1)] private int keyId = 1;

    public int KeyId => keyId;

    public override bool CanUseManually => false;

    public override void Use(Player player)
    {
    }
}
