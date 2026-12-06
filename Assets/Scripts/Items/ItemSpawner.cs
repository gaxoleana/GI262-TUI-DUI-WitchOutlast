using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private SpriteRenderer floor;
    [SerializeField] private ItemPickup[] itemPrefabs;
    [SerializeField, Min(0.1f)] private float spawnInterval = 120f;
    [SerializeField, Min(1)] private int maxItems = 5;
    [SerializeField, Min(0f)] private float spawnDistance = 1f;
    [SerializeField, Min(0f)] private float spawnClearance = 0.25f;

    private readonly List<ItemPickup> spawnedItems = new List<ItemPickup>();
    private readonly List<Collider2D> obstacles = new List<Collider2D>();
    private float spawnTimer;

    public int GroundItemCount
    {
        get
        {
            ClearMissingItems();
            return spawnedItems.Count;
        }
    }

    private void OnEnable()
    {
        gameManager.RunStarted += ResetSpawning;
    }

    private void OnDisable()
    {
        gameManager.RunStarted -= ResetSpawning;
    }

    private void ResetSpawning()
    {
        spawnTimer = spawnInterval;
        spawnedItems.Clear();
        spawnedItems.AddRange(FindObjectsByType<ItemPickup>(FindObjectsInactive.Exclude));
    }

    private void Update()
    {
        if (!gameManager.IsRunning || gameManager.IsPaused || Time.timeScale <= 0f)
        {
            return;
        }

        if (GroundItemCount >= maxItems)
        {
            spawnTimer = spawnInterval;
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnItem();
            spawnTimer = spawnInterval;
        }
    }

    private void ClearMissingItems()
    {
        for (int i = spawnedItems.Count - 1; i >= 0; i--)
        {
            if (spawnedItems[i] == null || spawnedItems[i].IsCollected || !spawnedItems[i].gameObject.activeInHierarchy)
            {
                spawnedItems.RemoveAt(i);
            }
        }
    }

    public ItemPickup SpawnItem()
    {
        if (!gameManager.IsRunning || gameManager.IsPaused || Time.timeScale <= 0f || GroundItemCount >= maxItems || itemPrefabs.Length == 0)
        {
            return null;
        }

        ItemPickup prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
        Vector2 position;

        if (!TrySelectSpawnPosition(prefab.WorldRadius, out position))
        {
            return null;
        }

        ItemPickup item = Instantiate(prefab, position, Quaternion.identity);
        spawnedItems.Add(item);
        return item;
    }

    private bool TrySelectSpawnPosition(float radius, out Vector2 position)
    {
        position = Vector2.zero;
        Bounds bounds = floor.bounds;
        float inset = radius + 0.1f;

        if (bounds.size.x <= inset * 2f || bounds.size.y <= inset * 2f)
        {
            return false;
        }

        float halfHeight = gameCamera.orthographicSize + radius + spawnDistance;
        float halfWidth = gameCamera.orthographicSize * gameCamera.aspect + radius + spawnDistance;
        Vector2 cameraPosition = gameCamera.transform.position;

        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector2 candidate = new Vector2(Random.Range(bounds.min.x + inset, bounds.max.x - inset),
                Random.Range(bounds.min.y + inset, bounds.max.y - inset));

            if (Mathf.Abs(candidate.x - cameraPosition.x) <= halfWidth && Mathf.Abs(candidate.y - cameraPosition.y) <= halfHeight)
            {
                continue;
            }

            if (HasObstacle(candidate, radius))
            {
                continue;
            }

            bool overlapsItem = false;

            foreach (ItemPickup item in spawnedItems)
            {
                if (Vector2.Distance(candidate, item.transform.position) < radius + item.WorldRadius + 0.25f)
                {
                    overlapsItem = true;
                    break;
                }
            }

            if (!overlapsItem)
            {
                position = candidate;
                return true;
            }
        }

        return false;
    }

    private bool HasObstacle(Vector2 position, float radius)
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        return Physics2D.OverlapCircle(position, radius + spawnClearance, filter, obstacles) > 0;
    }
}
