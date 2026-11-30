using UnityEngine;

public class HealingPotion : Item
{
    [SerializeField, Min(1)] private int healAmount = 50;

    public override void Use(Player player)
    {
        player.Heal(healAmount);
    }
}
