using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Player player;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text killCountText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private bool isRestarting;
    private static bool startNextRun;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStartRequest()
    {
        startNextRun = false;
    }

    private void OnEnable()
    {
        gameManager.RunEnded += ShowResults;
    }

    private void OnDisable()
    {
        gameManager.RunEnded -= ShowResults;
    }

    private IEnumerator Start()
    {
        endPanel.SetActive(false);

        if (startNextRun)
        {
            startNextRun = false;
            yield return null;
            gameManager.StartRun();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayGameMusic();
            }
        }
    }

    private void ShowResults()
    {
        int totalSeconds = Mathf.FloorToInt(gameManager.ElapsedTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timeText.text = "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00");
        killCountText.text = "Kills: " + gameManager.KillCount;
        levelText.text = "Level: " + player.Level;

        endPanel.SetActive(true);
        restartButton.Select();
    }

    public void RestartGame()
    {
        ReloadScene(true);
    }

    public void ReturnToMenu()
    {
        ReloadScene(false);
    }

    private void ReloadScene(bool startImmediately)
    {
        bool isShowingResults = !gameManager.IsRunning && endPanel.activeSelf;

        if (isRestarting || (!isShowingResults && !gameManager.IsMenuPaused))
        {
            return;
        }

        isRestarting = true;
        startNextRun = startImmediately;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SaveVolumeSettings();
        }
        restartButton.interactable = false;
        menuButton.interactable = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameObject.scene.path);
    }
}
