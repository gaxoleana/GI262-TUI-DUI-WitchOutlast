using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnChances
    {
        [Min(0f)] public float tank;
        [FormerlySerializedAs("range"), Min(0f)] public float mage;
        [Min(0f)] public float assassin;

        public SpawnChances(float tankChance, float mageChance, float assassinChance)
        {
            tank = tankChance;
            mage = mageChance;
            assassin = assassinChance;
        }
    }

    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Enemy[] additionalEnemyPrefabs;
    [SerializeField] private EnemyEndSession endSessionEnemyPrefab;
    [SerializeField, Min(0f)] private float endSessionSpawnTime = 1800f;
    [SerializeField, Min(1f)] private float spawnChanceInterval = 300f;
    [SerializeField] private SpawnChances[] spawnChancesByStep =
    {
        new SpawnChances(80f, 15f, 5f),
        new SpawnChances(75f, 15f, 10f),
        new SpawnChances(65f, 20f, 15f),
        new SpawnChances(55f, 25f, 20f),
        new SpawnChances(45f, 30f, 25f),
        new SpawnChances(37f, 33f, 30f),
        new SpawnChances(33.3333f, 33.3333f, 33.3333f)
    };
    [SerializeField] private Player player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private EnemyScaling scaling;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private SpriteRenderer floor;
    [SerializeField, Min(0.1f)] private float spawnInterval = 2f;
    [SerializeField, Min(1f)] private float spawnIntervalStepDuration = 300f;
    [SerializeField, Min(0f)] private float spawnIntervalDecreasePerStep = 0.25f;
    [SerializeField, Min(0.1f)] private float minimumSpawnInterval = 0.5f;
    [SerializeField, Min(1)] private int maxEnemies = 20;
    [SerializeField, Min(0.1f)] private float spawnDistance = 1f;
    [SerializeField, Min(0.1f)] private float spawnBandWidth = 2f;

    private bool CanSpawn => Time.timeScale > 0f && isSpawning && player != null && player.CurrentHealth > 0;

    private bool isSpawning;
    private float spawnTimer;
    private bool hasSpawnedEndSessionEnemy;

    public float GetSpawnInterval(float elapsedTime)
    {
        float initialInterval = Mathf.Max(0.1f, spawnInterval);
        float minimumInterval = Mathf.Clamp(minimumSpawnInterval, 0.1f, initialInterval);
        int step = Mathf.FloorToInt(Mathf.Max(0f, elapsedTime) / Mathf.Max(1f, spawnIntervalStepDuration));
        float decrease = step * Mathf.Max(0f, spawnIntervalDecreasePerStep);
        return Mathf.Max(minimumInterval, initialInterval - decrease);
    }

    private void Update()
    {
        if (!CanSpawn)
        {
            return;
        }

        SpawnEndSessionEnemy();
        float currentInterval = GetSpawnInterval(gameManager.ElapsedTime);
        spawnTimer = Mathf.Min(spawnTimer, currentInterval);
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = currentInterval;
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        spawnTimer = GetSpawnInterval(gameManager.ElapsedTime);
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void ResetRun()
    {
        hasSpawnedEndSessionEnemy = false;
    }

    public EnemyEndSession SpawnEndSessionEnemy()
    {
        if (hasSpawnedEndSessionEnemy || !isSpawning || endSessionEnemyPrefab == null
            || gameManager == null || !gameManager.IsRunning || gameManager.IsPaused
            || gameManager.ElapsedTime < endSessionSpawnTime || Time.timeScale <= 0f
            || player == null || player.CurrentHealth <= 0 || floor == null || gameCamera == null)
        {
            return null;
        }

        if (!TrySelectEndSessionPosition(out Vector2 position))
        {
            return null;
        }

        EnemyEndSession enemy = Instantiate(endSessionEnemyPrefab, position, Quaternion.identity);
        enemy.Initialize(player.transform, endSessionEnemyPrefab.BaseHealth, endSessionEnemyPrefab.BaseDamage);
        hasSpawnedEndSessionEnemy = true;
        return enemy;
    }

    private bool TrySelectEndSessionPosition(out Vector2 position)
    {
        float radius = GetEnemyRadius(endSessionEnemyPrefab);
        int wallMask = LayerMask.GetMask("Wall");

        for (int attempt = 0; attempt < 20; attempt++)
        {
            if (TrySelectSpawnPosition(endSessionEnemyPrefab, out position)
                && Physics2D.OverlapCircle(position, radius, wallMask) == null)
            {
                return true;
            }
        }

        Bounds bounds = floor.bounds;
        float inset = radius + 0.5f;

        if (bounds.size.x > inset * 2f && bounds.size.y > inset * 2f)
        {
            for (int attempt = 0; attempt < 40; attempt++)
            {
                position = new Vector2(Random.Range(bounds.min.x + inset, bounds.max.x - inset),
                    Random.Range(bounds.min.y + inset, bounds.max.y - inset));

                bool clear = EnemyPathfinding.Instance != null
                    ? EnemyPathfinding.Instance.IsPositionClear(position, radius)
                    : Physics2D.OverlapCircle(position, radius, wallMask) == null;

                if (Vector2.Distance(position, player.transform.position) > radius + 2f && clear)
                {
                    return true;
                }
            }
        }

        position = Vector2.zero;
        return false;
    }

    public Enemy SpawnEnemy()
    {
        if (!CanSpawn)
        {
            return null;
        }

        if (enemyPrefab == null || gameCamera == null || floor == null || gameManager == null || scaling == null)
        {
            return null;
        }

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);

        if (enemies.Length >= maxEnemies)
        {
            return null;
        }

        Enemy selectedPrefab = SelectEnemyPrefab();
        Vector2 spawnPosition;

        if (!TrySelectSpawnPosition(selectedPrefab, out spawnPosition))
        {
            return null;
        }

        float elapsedTime = gameManager.ElapsedTime;
        int scaledHealth = scaling.CalculateHealth(selectedPrefab.BaseHealth, elapsedTime);
        int health = Mathf.Max(1, Mathf.CeilToInt(scaledHealth * selectedPrefab.HealthMultiplier));
        int damage = scaling.CalculateDamage(selectedPrefab.BaseDamage, elapsedTime);

        Enemy enemy = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity);
        enemy.Initialize(player.transform, health, damage);
        return enemy;
    }

    public Vector3 GetSpawnChances(float elapsedTime)
    {
        if (spawnChancesByStep == null || spawnChancesByStep.Length == 0)
        {
            return new Vector3(80f, 15f, 5f);
        }

        float interval = Mathf.Max(1f, spawnChanceInterval);
        int step = Mathf.FloorToInt(Mathf.Max(0f, elapsedTime) / interval);
        int index = Mathf.Min(step, spawnChancesByStep.Length - 1);
        SpawnChances chances = spawnChancesByStep[index];
        Vector3 weights = new Vector3(Mathf.Max(0f, chances.tank),
            Mathf.Max(0f, chances.mage), Mathf.Max(0f, chances.assassin));
        float totalWeight = weights.x + weights.y + weights.z;

        if (totalWeight <= 0f)
        {
            return new Vector3(80f, 15f, 5f);
        }

        return weights / totalWeight * 100f;
    }

    private float GetSpawnWeight(Enemy prefab, Vector3 chances)
    {
        if (prefab is EnemyMage)
        {
            return chances.y;
        }

        if (prefab is EnemyAssassin)
        {
            return chances.z;
        }

        return chances.x;
    }

    private Enemy SelectEnemyPrefab()
    {
        List<Enemy> prefabs = new List<Enemy> { enemyPrefab };

        if (additionalEnemyPrefabs != null)
        {
            foreach (Enemy prefab in additionalEnemyPrefabs)
            {
                if (prefab != null)
                {
                    prefabs.Add(prefab);
                }
            }
        }

        Vector3 chances = GetSpawnChances(gameManager.ElapsedTime);
        float totalWeight = 0f;

        foreach (Enemy prefab in prefabs)
        {
            totalWeight += GetSpawnWeight(prefab, chances);
        }

        float randomWeight = Random.value * totalWeight;
        float accumulatedWeight = 0f;

        foreach (Enemy prefab in prefabs)
        {
            float weight = GetSpawnWeight(prefab, chances);
            accumulatedWeight += weight;

            if (weight > 0f && randomWeight <= accumulatedWeight)
            {
                return prefab;
            }
        }

        return enemyPrefab;
    }

    private float GetEnemyRadius(Enemy prefab)
    {
        CircleCollider2D collider = prefab.GetComponent<CircleCollider2D>();
        Vector3 scale = prefab.transform.lossyScale;
        return collider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
    }

    private bool TrySelectSpawnPosition(Enemy selectedPrefab, out Vector2 spawnPosition)
    {
        spawnPosition = Vector2.zero;

        float enemyRadius = GetEnemyRadius(selectedPrefab);
        float floorInset = enemyRadius + 0.05f;

        Bounds floorBounds = floor.bounds;
        Vector3 cameraPosition = gameCamera.transform.position;
        float halfCameraHeight = gameCamera.orthographicSize;
        float halfCameraWidth = halfCameraHeight * gameCamera.aspect;
        float viewMargin = enemyRadius + spawnDistance;

        float left = cameraPosition.x - halfCameraWidth - viewMargin;
        float right = cameraPosition.x + halfCameraWidth + viewMargin;
        float bottom = cameraPosition.y - halfCameraHeight - viewMargin;
        float top = cameraPosition.y + halfCameraHeight + viewMargin;

        List<Rect> spawnAreas = new List<Rect>();
        AddSpawnArea(spawnAreas, left - spawnBandWidth, bottom, left, top, floorBounds, floorInset);
        AddSpawnArea(spawnAreas, right, bottom, right + spawnBandWidth, top, floorBounds, floorInset);
        AddSpawnArea(spawnAreas, left, bottom - spawnBandWidth, right, bottom, floorBounds, floorInset);
        AddSpawnArea(spawnAreas, left, top, right, top + spawnBandWidth, floorBounds, floorInset);

        if (spawnAreas.Count == 0)
        {
            return false;
        }

        for (int attempt = 0; attempt < 20; attempt++)
        {
            int areaIndex = Random.Range(0, spawnAreas.Count);
            Rect selectedArea = spawnAreas[areaIndex];
            float spawnX = Random.Range(selectedArea.xMin, selectedArea.xMax);
            float spawnY = Random.Range(selectedArea.yMin, selectedArea.yMax);
            Vector2 candidate = new Vector2(spawnX, spawnY);

            if (EnemyPathfinding.Instance == null || EnemyPathfinding.Instance.IsPositionClear(candidate, enemyRadius))
            {
                spawnPosition = candidate;
                return true;
            }
        }

        return false;
    }

    private void AddSpawnArea(List<Rect> spawnAreas, float minX, float minY, float maxX, float maxY,
        Bounds floorBounds, float floorInset)
    {
        minX = Mathf.Max(minX, floorBounds.min.x + floorInset);
        minY = Mathf.Max(minY, floorBounds.min.y + floorInset);
        maxX = Mathf.Min(maxX, floorBounds.max.x - floorInset);
        maxY = Mathf.Min(maxY, floorBounds.max.y - floorInset);

        if (minX < maxX && minY < maxY)
        {
            Rect spawnArea = Rect.MinMaxRect(minX, minY, maxX, maxY);
            spawnAreas.Add(spawnArea);
        }
    }
}
