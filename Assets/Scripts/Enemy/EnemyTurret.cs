using UnityEngine;

public class EnemyTurret : EnemyMage
{
    [SerializeField] private GameManager gameManager;

    protected override void Awake()
    {
        base.Awake();

        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }
    }

    protected override void FixedUpdate()
    {
        if (gameManager == null || !gameManager.IsRunning || gameManager.IsPaused)
        {
            StopMoving();
            return;
        }

        base.FixedUpdate();
    }

    protected override void UpdateMovement(float distance, float shootingRange)
    {
        StopMoving();
    }
}
