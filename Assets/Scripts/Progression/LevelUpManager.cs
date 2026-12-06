using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelUpManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Staff staff;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button staffButton;
    [SerializeField] private TMP_Text staffName;
    [SerializeField] private FireSpell fireSpell;
    [SerializeField] private Button fireSpellButton;
    [SerializeField] private TMP_Text fireSpellName;
    [SerializeField] private AcidSpit acidSpit;
    [SerializeField] private Button acidSpitButton;
    [SerializeField] private TMP_Text acidSpitName;

    private Weapon[] weapons;
    private Button[] buttons;
    private int pendingUpgrades;
    private int pendingMaxUpgrades;

    public int PendingUpgrades => pendingUpgrades + pendingMaxUpgrades;

    public bool IsChoosingUpgrade => PendingUpgrades > 0 && upgradePanel.activeSelf;

    private void Awake()
    {
        weapons = new Weapon[] { staff, fireSpell, acidSpit };
        buttons = new Button[] { staffButton, fireSpellButton, acidSpitButton };
        ResetChoices();
    }

    private void OnEnable()
    {
        player.LeveledUp += QueueUpgrade;
        gameManager.RunStarted += ResetChoices;
        gameManager.RunEnded += ResetChoices;
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.LeveledUp -= QueueUpgrade;
        }

        if (gameManager != null)
        {
            gameManager.RunStarted -= ResetChoices;
            gameManager.RunEnded -= ResetChoices;
            gameManager.ResumeRun();
        }

        ResetChoices();
    }

    private void QueueUpgrade()
    {
        if (!gameManager.IsRunning || player.CurrentHealth <= 0 || !HasAvailableUpgrades())
        {
            return;
        }

        pendingUpgrades++;
        ShowUpgradeChoices();
    }

    public void ShowUpgradeChoices()
    {
        if (gameManager.IsMenuPaused)
        {
            return;
        }

        if (PendingUpgrades <= 0 || !HasAvailableUpgrades() || !gameManager.IsRunning || player.CurrentHealth <= 0)
        {
            FinishChoices();
            return;
        }

        if (!gameManager.IsPaused && !gameManager.PauseRun())
        {
            ResetChoices();
            return;
        }

        RefreshChoice(staff, staffButton, staffName);
        RefreshChoice(fireSpell, fireSpellButton, fireSpellName);
        RefreshChoice(acidSpit, acidSpitButton, acidSpitName);
        upgradePanel.SetActive(true);

        foreach (Button button in buttons)
        {
            if (button != null && button.interactable)
            {
                button.Select();
                break;
            }
        }
    }

    public void ChooseStaffUpgrade()
    {
        ChooseUpgrade(staff);
    }

    public bool QueueMaxWeaponUpgrade(Player recipient)
    {
        if (recipient != player || !gameManager.IsRunning || player.CurrentHealth <= 0 || !HasAvailableUpgrades())
        {
            return false;
        }

        int availableWeapons = CountAvailableUpgrades();

        if (pendingMaxUpgrades >= availableWeapons)
        {
            return false;
        }

        pendingMaxUpgrades++;
        ShowUpgradeChoices();
        return PendingUpgrades > 0;
    }

    public void ChooseFireSpellUpgrade()
    {
        ChooseUpgrade(fireSpell);
    }

    public void ChooseAcidSpitUpgrade()
    {
        ChooseUpgrade(acidSpit);
    }

    private bool HasAvailableUpgrades()
    {
        return CountAvailableUpgrades() > 0;
    }

    private int CountAvailableUpgrades()
    {
        int count = 0;

        foreach (Weapon weapon in weapons)
        {
            if (weapon != null && weapon.CanUpgrade)
            {
                count++;
            }
        }

        return count;
    }

    private void RefreshChoice(Weapon weapon, Button button, TMP_Text title)
    {
        if (weapon == null || button == null || title == null)
        {
            return;
        }

        button.interactable = weapon.CanUpgrade;

        if (!weapon.CanUpgrade)
        {
            title.text = weapon.DisplayName + " LV " + weapon.WeaponLevel + " MAX";
        }
        else if (pendingMaxUpgrades > 0)
        {
            title.text = weapon.DisplayName + " LV " + weapon.WeaponLevel + " > LV " + weapon.MaxLevel + " MAX";
        }
        else if (!weapon.IsUnlocked)
        {
            title.text = "Learn " + weapon.DisplayName + " LV 1";
        }
        else
        {
            title.text = weapon.DisplayName + " LV " + weapon.WeaponLevel + " > LV " + (weapon.WeaponLevel + 1);
        }
    }

    private void ChooseUpgrade(Weapon weapon)
    {
        if (!IsChoosingUpgrade || !gameManager.IsRunning || !gameManager.IsPaused || player.CurrentHealth <= 0)
        {
            return;
        }

        bool isMaxUpgrade = pendingMaxUpgrades > 0;
        bool upgraded = isMaxUpgrade
            ? upgradeManager.MaxUpgradeWeapon(weapon)
            : upgradeManager.UpgradeWeapon(weapon);

        if (!upgraded)
        {
            return;
        }

        if (isMaxUpgrade)
        {
            pendingMaxUpgrades--;
        }
        else
        {
            pendingUpgrades--;
        }
        ShowUpgradeChoices();
    }

    private void FinishChoices()
    {
        ResetChoices();
        gameManager.ResumeRun();
    }

    private void ResetChoices()
    {
        pendingUpgrades = 0;
        pendingMaxUpgrades = 0;

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }

        if (upgradePanel != null && EventSystem.current != null
            && EventSystem.current.currentSelectedGameObject != null
            && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(upgradePanel.transform))
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
