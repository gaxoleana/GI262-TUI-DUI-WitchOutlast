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
    [SerializeField] private TMP_Text staffDescription;
    [SerializeField] private FireSpell fireSpell;
    [SerializeField] private Button fireSpellButton;
    [SerializeField] private TMP_Text fireSpellName;
    [SerializeField] private TMP_Text fireSpellDescription;
    [SerializeField] private AcidSpit acidSpit;
    [SerializeField] private Button acidSpitButton;
    [SerializeField] private TMP_Text acidSpitName;
    [SerializeField] private TMP_Text acidSpitDescription;

    private int pendingUpgrades;

    public int PendingUpgrades
    {
        get { return pendingUpgrades; }
    }

    public bool IsChoosingUpgrade
    {
        get { return pendingUpgrades > 0 && upgradePanel.activeSelf; }
    }

    private void Awake()
    {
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
        if (pendingUpgrades <= 0 || !HasAvailableUpgrades() || !gameManager.IsRunning || player.CurrentHealth <= 0)
        {
            FinishChoices();
            return;
        }

        if (!gameManager.IsPaused && !gameManager.PauseRun())
        {
            ResetChoices();
            return;
        }

        RefreshChoice(staff, staffButton, staffName, staffDescription);
        RefreshChoice(fireSpell, fireSpellButton, fireSpellName, fireSpellDescription);
        RefreshChoice(acidSpit, acidSpitButton, acidSpitName, acidSpitDescription);
        upgradePanel.SetActive(true);

        if (staffButton.interactable)
        {
            staffButton.Select();
        }
        else if (fireSpellButton != null && fireSpellButton.interactable)
        {
            fireSpellButton.Select();
        }
        else if (acidSpitButton != null && acidSpitButton.interactable)
        {
            acidSpitButton.Select();
        }
    }

    public void ChooseStaffUpgrade()
    {
        ChooseUpgrade(staff);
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
        return (staff != null && staff.CanUpgrade)
            || (fireSpell != null && fireSpell.CanUpgrade)
            || (acidSpit != null && acidSpit.CanUpgrade);
    }

    private void RefreshChoice(Weapon weapon, Button button, TMP_Text title, TMP_Text description)
    {
        if (weapon == null || button == null || title == null || description == null)
        {
            return;
        }

        button.interactable = weapon.CanUpgrade;

        if (!weapon.CanUpgrade)
        {
            title.text = weapon.DisplayName + " LV " + weapon.WeaponLevel + " MAX";
            description.text = "Fully upgraded";
        }
        else if (!weapon.IsUnlocked)
        {
            title.text = "Learn " + weapon.DisplayName + " LV 1";
            description.text = weapon.GetUpgradeDescription();
        }
        else
        {
            title.text = weapon.DisplayName + " LV " + weapon.WeaponLevel + " > LV " + (weapon.WeaponLevel + 1);
            description.text = weapon.GetUpgradeDescription();
        }
    }

    private void ChooseUpgrade(Weapon weapon)
    {
        if (!IsChoosingUpgrade || !gameManager.IsRunning || !gameManager.IsPaused || player.CurrentHealth <= 0)
        {
            return;
        }

        if (!upgradeManager.UpgradeWeapon(weapon))
        {
            return;
        }

        pendingUpgrades--;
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
