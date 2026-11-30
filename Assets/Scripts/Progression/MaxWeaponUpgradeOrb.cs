using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class MaxWeaponUpgradeOrb : MonoBehaviour
{
    private LevelUpManager levelUpManager;
    private bool collected;

    private void Awake()
    {
        levelUpManager = FindAnyObjectByType<LevelUpManager>();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (collected || levelUpManager == null)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();

        if (player == null || !levelUpManager.QueueMaxWeaponUpgrade(player))
        {
            return;
        }

        collected = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
