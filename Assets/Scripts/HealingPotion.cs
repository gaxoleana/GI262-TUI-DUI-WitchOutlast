using UnityEngine;

[CreateAssetMenu(menuName = "Witch Outlast/Items/Healing Potion")]
public class HealingPotion : ItemData
{
    [SerializeField, Min(1)] private int healAmount = 50;

    public override void Use(Player player)
    {
        player.Heal(healAmount);
    }
}
