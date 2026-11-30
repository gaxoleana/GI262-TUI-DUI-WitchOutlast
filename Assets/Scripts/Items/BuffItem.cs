using UnityEngine;

public abstract class BuffItem : Item
{
    [SerializeField, Min(0.01f)] private float buffAmount = 0.5f;
    [SerializeField, Min(0.1f)] private float duration = 10f;
    public abstract BuffType Type { get; }

    public override void Use(Player player)
    {
        player.Buffs.ApplyBuff(Type, buffAmount, duration);
    }
}
