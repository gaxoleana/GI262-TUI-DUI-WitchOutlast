using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(-100)]
public class EnemyPathfinding : MonoBehaviour
{
    private class FlowField
    {
        public float radius;
        public bool[] walkable;
        public byte[] connections;
        public int[] distances;
        public int goal = -2;
    }

    public static EnemyPathfinding Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Grid mapGrid;
    [SerializeField, Min(0.1f)] private float cellSize = 0.5f;
    [SerializeField, Min(0.05f)] private float refreshInterval = 0.25f;
    [SerializeField, Min(0f)] private float clearance = 0.03f;
    [SerializeField] private LayerMask obstacleLayers = (1 << 0) | (1 << 10) | (1 << 20) | (1 << 21) | (1 << 22);

    private readonly Dictionary<int, FlowField> fields = new Dictionary<int, FlowField>();
    private readonly Queue<int> frontier = new Queue<int>();
    private readonly List<Collider2D> overlaps = new List<Collider2D>();
    private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();
    private readonly Vector2Int[] directions = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };
    private ContactFilter2D obstacleFilter;
    private Bounds bounds;
    private Vector2 origin;
    private int width;
    private int height;
    private float refreshTimer;

    private void Awake()
    {
        Instance = this;
        RebuildGrid();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || player == null)
        {
            return;
        }

        refreshTimer -= Time.deltaTime;

        if (refreshTimer > 0f)
        {
            return;
        }

        refreshTimer = refreshInterval;

        foreach (FlowField field in fields.Values)
        {
            UpdateFlowField(field);
        }
    }

    public void RebuildGrid()
    {
        fields.Clear();
        width = 0;
        height = 0;
        refreshTimer = 0f;
        obstacleFilter = new ContactFilter2D();
        obstacleFilter.SetLayerMask(obstacleLayers);
        obstacleFilter.useTriggers = false;
        Physics2D.SyncTransforms();

        if (mapGrid == null)
        {
            return;
        }

        bool hasBounds = false;

        foreach (Tilemap tilemap in mapGrid.GetComponentsInChildren<Tilemap>())
        {
            BoundsInt cells = tilemap.cellBounds;

            if (cells.size.x == 0 || cells.size.y == 0)
            {
                continue;
            }

            Vector3 minimum = tilemap.CellToWorld(cells.min);
            Vector3 maximum = tilemap.CellToWorld(cells.max);

            if (!hasBounds)
            {
                bounds = new Bounds(minimum, Vector3.zero);
                hasBounds = true;
            }

            bounds.Encapsulate(minimum);
            bounds.Encapsulate(maximum);
        }

        if (hasBounds)
        {
            cellSize = Mathf.Max(0.1f, cellSize);
            origin = (Vector2)bounds.min + Vector2.one * cellSize * 0.5f;
            width = Mathf.CeilToInt(bounds.size.x / cellSize);
            height = Mathf.CeilToInt(bounds.size.y / cellSize);
        }
    }

    public Vector2 GetDirection(Vector2 position, float radius, float moveDistance)
    {
        if (player == null || moveDistance <= 0f)
        {
            return Vector2.zero;
        }

        Vector2 target = player.transform.position;

        if (CanTravel(position, target, radius))
        {
            return Vector2.ClampMagnitude((target - position) / moveDistance, 1f);
        }

        FlowField field = GetField(radius);

        if (field == null)
        {
            return Vector2.zero;
        }

        int current = FindCell(field, position, radius, true);

        if (current < 0)
        {
            return Vector2.zero;
        }

        int next = current;

        for (int direction = 0; direction < directions.Length; direction++)
        {
            if ((field.connections[current] & (1 << direction)) == 0)
            {
                continue;
            }

            int neighbor = GetNeighbor(current, direction);

            if (field.distances[neighbor] >= 0 && field.distances[neighbor] < field.distances[next]
                && CanTravel(position, CellPosition(neighbor), radius))
            {
                next = neighbor;
            }
        }

        Vector2 destination = CellPosition(next);
        return Vector2.ClampMagnitude((destination - position) / moveDistance, 1f);
    }

    public Vector2 GetRetreatDirection(Vector2 position, float radius, float moveDistance)
    {
        if (player == null || moveDistance <= 0f)
        {
            return Vector2.zero;
        }

        Vector2 away = position - (Vector2)player.transform.position;

        if (away.sqrMagnitude < 0.001f)
        {
            away = Vector2.right;
        }

        Vector2 destination = position + away.normalized * Mathf.Max(cellSize, moveDistance);

        if (CanTravel(position, destination, radius))
        {
            return away.normalized;
        }

        FlowField field = GetField(radius);
        int current = field == null ? -1 : FindCell(field, position, radius, true);

        if (current < 0)
        {
            return Vector2.zero;
        }

        int next = current;

        for (int direction = 0; direction < directions.Length; direction++)
        {
            if ((field.connections[current] & (1 << direction)) == 0)
            {
                continue;
            }

            int neighbor = GetNeighbor(current, direction);

            if (field.distances[neighbor] > field.distances[next]
                && CanTravel(position, CellPosition(neighbor), radius))
            {
                next = neighbor;
            }
        }

        return Vector2.ClampMagnitude((CellPosition(next) - position) / moveDistance, 1f);
    }

    public bool IsPositionClear(Vector2 position, float radius)
    {
        return Physics2D.OverlapCircle(position, radius, obstacleFilter, overlaps) == 0;
    }

    private bool CanTravel(Vector2 start, Vector2 end, float radius)
    {
        Vector2 offset = end - start;

        if (offset.sqrMagnitude < 0.000001f)
        {
            return true;
        }

        return IsPositionClear(end, radius)
            && Physics2D.CircleCast(start, Mathf.Max(0.01f, radius), offset.normalized,
                obstacleFilter, hits, offset.magnitude) == 0;
    }

    private FlowField GetField(float radius)
    {
        if (width == 0 || height == 0)
        {
            return null;
        }

        int key = Mathf.CeilToInt((radius + clearance) / 0.05f);

        if (fields.TryGetValue(key, out FlowField existing))
        {
            return existing;
        }

        FlowField field = new FlowField
        {
            radius = key * 0.05f,
            walkable = new bool[width * height],
            connections = new byte[width * height],
            distances = new int[width * height]
        };

        for (int cell = 0; cell < field.walkable.Length; cell++)
        {
            Vector2 point = CellPosition(cell);
            bool inside = point.x >= bounds.min.x + field.radius && point.x <= bounds.max.x - field.radius
                && point.y >= bounds.min.y + field.radius && point.y <= bounds.max.y - field.radius;
            field.walkable[cell] = inside && IsPositionClear(point, field.radius);
        }

        for (int cell = 0; cell < field.walkable.Length; cell++)
        {
            if (!field.walkable[cell])
            {
                continue;
            }

            for (int direction = 0; direction < 2; direction++)
            {
                int neighbor = GetNeighbor(cell, direction);

                if (neighbor >= 0 && field.walkable[neighbor]
                    && CanTravel(CellPosition(cell), CellPosition(neighbor), field.radius))
                {
                    field.connections[cell] |= (byte)(1 << direction);
                    field.connections[neighbor] |= (byte)(1 << (direction + 2));
                }
            }
        }

        fields.Add(key, field);
        UpdateFlowField(field);
        return field;
    }

    private void UpdateFlowField(FlowField field)
    {
        int goal = FindCell(field, player.transform.position, 0.01f, false);

        if (goal == field.goal)
        {
            return;
        }

        field.goal = goal;
        frontier.Clear();

        for (int cell = 0; cell < field.distances.Length; cell++)
        {
            field.distances[cell] = -1;
        }

        if (goal < 0)
        {
            return;
        }

        field.distances[goal] = 0;
        frontier.Enqueue(goal);

        while (frontier.Count > 0)
        {
            int current = frontier.Dequeue();

            for (int direction = 0; direction < directions.Length; direction++)
            {
                if ((field.connections[current] & (1 << direction)) == 0)
                {
                    continue;
                }

                int neighbor = GetNeighbor(current, direction);

                if (field.distances[neighbor] >= 0)
                {
                    continue;
                }

                field.distances[neighbor] = field.distances[current] + 1;
                frontier.Enqueue(neighbor);
            }
        }
    }

    private int FindCell(FlowField field, Vector2 position, float radius, bool requireRoute)
    {
        int centerX = Mathf.RoundToInt((position.x - origin.x) / cellSize);
        int centerY = Mathf.RoundToInt((position.y - origin.y) / cellSize);
        int searchRadius = Mathf.Max(2, Mathf.CeilToInt(field.radius / cellSize) + 1);

        for (int ring = 0; ring <= searchRadius; ring++)
        {
            int best = -1;
            float bestDistance = float.PositiveInfinity;

            for (int y = centerY - ring; y <= centerY + ring; y++)
            {
                for (int x = centerX - ring; x <= centerX + ring; x++)
                {
                    if (x < 0 || x >= width || y < 0 || y >= height
                        || Mathf.Max(Mathf.Abs(x - centerX), Mathf.Abs(y - centerY)) != ring)
                    {
                        continue;
                    }

                    int cell = y * width + x;
                    float distance = ((Vector2)CellPosition(cell) - position).sqrMagnitude;

                    if (field.walkable[cell] && (!requireRoute || field.distances[cell] >= 0)
                        && distance < bestDistance && CanTravel(position, CellPosition(cell), radius))
                    {
                        best = cell;
                        bestDistance = distance;
                    }
                }
            }

            if (best >= 0)
            {
                return best;
            }
        }

        return -1;
    }

    private int GetNeighbor(int cell, int direction)
    {
        int x = cell % width + directions[direction].x;
        int y = cell / width + directions[direction].y;
        return x >= 0 && x < width && y >= 0 && y < height ? y * width + x : -1;
    }

    private Vector2 CellPosition(int cell)
    {
        return origin + new Vector2(cell % width, cell / width) * cellSize;
    }
}
