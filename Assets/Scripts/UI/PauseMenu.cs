using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LevelUpManager levelUpManager;
    [SerializeField] private GameOverUI gameOverUI;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text masterValue;
    [SerializeField] private TMP_Text musicValue;
    [SerializeField] private TMP_Text sfxValue;

    private InputAction pauseAction;

    private void Awake()
    {
        HidePanel();
    }

    private void OnEnable()
    {
        pauseAction = InputSystem.actions.FindAction("Player/Pause", true);
        pauseAction.performed += OnPause;
        pauseAction.Enable();
        gameManager.RunStarted += HidePanel;
        gameManager.RunEnded += HidePanel;
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPause;
            pauseAction.Disable();
        }

        if (gameManager != null)
        {
            gameManager.RunStarted -= HidePanel;
            gameManager.RunEnded -= HidePanel;

            if (gameManager.IsMenuPaused && pausePanel != null && audioManager != null && levelUpManager != null)
            {
                ResumeGame();
            }
        }

        HidePanel();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (pausePanel.activeSelf && gameManager.IsMenuPaused)
        {
            ResumeGame();
            return;
        }

        if (levelUpManager.IsChoosingUpgrade || !gameManager.PauseForMenu())
        {
            return;
        }

        masterSlider.SetValueWithoutNotify(audioManager.MasterVolume);
        musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
        sfxSlider.SetValueWithoutNotify(audioManager.SfxVolume);
        SetPercentage(masterValue, audioManager.MasterVolume);
        SetPercentage(musicValue, audioManager.MusicVolume);
        SetPercentage(sfxValue, audioManager.SfxVolume);
        pausePanel.SetActive(true);
        resumeButton.Select();
    }

    public void ResumeGame()
    {
        if (!gameManager.IsMenuPaused)
        {
            return;
        }

        HidePanel();
        audioManager.SaveVolumeSettings();
        gameManager.ResumeRun();

        if (levelUpManager.PendingUpgrades > 0)
        {
            levelUpManager.ShowUpgradeChoices();
        }
    }

    public void RestartGame()
    {
        if (pausePanel.activeSelf && gameManager.IsMenuPaused)
        {
            gameOverUI.RestartGame();
        }
    }

    public void ReturnToMenu()
    {
        if (pausePanel.activeSelf && gameManager.IsMenuPaused)
        {
            gameOverUI.ReturnToMenu();
        }
    }

    public void SetMasterVolume(float volume)
    {
        audioManager.SetMasterVolume(volume);
        SetPercentage(masterValue, audioManager.MasterVolume);
    }

    public void SetMusicVolume(float volume)
    {
        audioManager.SetMusicVolume(volume);
        SetPercentage(musicValue, audioManager.MusicVolume);
    }

    public void SetSfxVolume(float volume)
    {
        audioManager.SetSfxVolume(volume);
        SetPercentage(sfxValue, audioManager.SfxVolume);
    }

    private void SetPercentage(TMP_Text label, float volume)
    {
        label.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    private void HidePanel()
    {
        if (pausePanel == null)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null
            && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(pausePanel.transform))
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        pausePanel.SetActive(false);
    }
}
