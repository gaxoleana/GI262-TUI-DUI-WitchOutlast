using UnityEngine;

public class GameManager : MonoBehaviour
{
    public event System.Action RunStarted;
    public event System.Action RunEnded;

    [SerializeField] private Player player;
    [SerializeField] private EnemySpawner enemySpawner;
    private bool isRunning;
    private float elapsedTime;
    private int killCount;
    private bool isPaused;
    private bool isMenuPaused;
    private float resumeTimeScale = 1f;

    public bool IsRunning => isRunning;

    public bool IsPaused => isPaused;

    public bool IsMenuPaused => isPaused && isMenuPaused;

    public float ElapsedTime => elapsedTime;

    public int KillCount => killCount;

    private void OnEnable()
    {
        Enemy.Killed += RegisterKill;
    }

    private void OnDisable()
    {
        Enemy.Killed -= RegisterKill;

        if (isPaused)
        {
            Time.timeScale = resumeTimeScale;
            isPaused = false;
            isMenuPaused = false;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        player.SetMovementEnabled(false);
        player.SetWeaponsEnabled(false);
        enemySpawner.StopSpawning();
    }

    public void StartRun()
    {
        if (isRunning || player.CurrentHealth <= 0)
        {
            return;
        }

        Time.timeScale = 1f;
        isPaused = false;
        isMenuPaused = false;
        elapsedTime = 0f;
        killCount = 0;
        player.ResetProgression();
        player.ResetWeapons();
        isRunning = true;
        player.SetMovementEnabled(true);
        player.SetWeaponsEnabled(true);
        enemySpawner.ResetRun();
        enemySpawner.StartSpawning();

        RunStarted?.Invoke();
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        if (player.CurrentHealth <= 0)
        {
            EndRun();
            return;
        }

        if (isPaused)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
    }

    public bool PauseRun()
    {
        if (!isRunning || isPaused || player.CurrentHealth <= 0)
        {
            return false;
        }

        resumeTimeScale = Time.timeScale;
        isPaused = true;
        isMenuPaused = false;
        Time.timeScale = 0f;
        player.SetMovementEnabled(false);
        return true;
    }

    public bool PauseForMenu()
    {
        if (!PauseRun())
        {
            return false;
        }

        isMenuPaused = true;
        return true;
    }

    public void ResumeRun()
    {
        if (!isRunning || !isPaused)
        {
            return;
        }

        isPaused = false;
        isMenuPaused = false;
        Time.timeScale = resumeTimeScale;
        player.SetMovementEnabled(true);
    }

    private void RegisterKill()
    {
        if (isRunning)
        {
            killCount++;
        }
    }

    public void EndRun()
    {
        if (!isRunning)
        {
            return;
        }

        isRunning = false;
        isMenuPaused = false;
        player.Buffs.ClearBuffs();

        if (isPaused)
        {
            Time.timeScale = resumeTimeScale;
            isPaused = false;
        }

        enemySpawner.StopSpawning();
        player.SetMovementEnabled(false);
        player.SetWeaponsEnabled(false);

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);

        foreach (Enemy enemy in enemies)
        {
            enemy.enabled = false;
        }

        Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsInactive.Exclude);

        foreach (Projectile projectile in projectiles)
        {
            projectile.enabled = false;
        }

        EnemyProjectile[] enemyProjectiles = FindObjectsByType<EnemyProjectile>(FindObjectsInactive.Exclude);

        foreach (EnemyProjectile projectile in enemyProjectiles)
        {
            projectile.enabled = false;
        }

        RunEnded?.Invoke();
    }
}
