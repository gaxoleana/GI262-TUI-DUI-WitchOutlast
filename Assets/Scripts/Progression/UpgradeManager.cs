using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public bool MaxUpgradeWeapon(Weapon weapon)
    {
        if (weapon == null || !weapon.CanUpgrade)
        {
            return false;
        }

        while (weapon.CanUpgrade)
        {
            if (!weapon.Upgrade())
            {
                return false;
            }
        }

        return true;
    }

    public bool UpgradeWeapon(Weapon weapon)
    {
        if (weapon == null)
        {
            return false;
        }

        return weapon.Upgrade();
    }
}
