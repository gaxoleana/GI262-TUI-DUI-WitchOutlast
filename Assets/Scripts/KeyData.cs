using UnityEngine;

[CreateAssetMenu(menuName = "Items/Key")]
public class KeyData : ItemData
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
