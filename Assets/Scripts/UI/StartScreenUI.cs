using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartScreenUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private Button startButton;

    private bool hasStarted;

    private void OnEnable()
    {
        gameManager.RunStarted += HidePanel;
    }

    private void OnDisable()
    {
        gameManager.RunStarted -= HidePanel;
    }

    private void Start()
    {
        startPanel.SetActive(true);

        if (startButton != null)
        {
            startButton.Select();
        }
    }

    public void StartGame()
    {

        if (hasStarted || gameManager.IsRunning)
        {
            return;
        }

        //Sound เปลี่ยนเพลงจากหน้าเริ่มเกมไปหน้าเกมเพลย์
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameMusic();
        }
        else
        {
            Debug.LogWarning("ไม่พบ AudioManager ใน Scene");
        }

        gameManager.StartRun();
    }

    private void HidePanel()
    {
        hasStarted = true;

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null
            && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(startPanel.transform))
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        startPanel.SetActive(false);
    }

    public void ExitGame()
    {
        if (hasStarted || gameManager.IsRunning || !startPanel.activeSelf)
        {
            return;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
