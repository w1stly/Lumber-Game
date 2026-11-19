using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using DreamSquad.Game.Door;
using DreamSquad.Game.Interactions.Keys;
using DreamSquad.Enemy;
using DreamSquad.Game.Spawn;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEngine.AI;






#if UNITY_EDITOR
using UnityEditor;
#endif

public class MazeGenerator : MonoBehaviour
{
    [Header("Размеры (в клетках / метрах)")]
    [Min(5)] public int width = 25;
    [Min(5)] public int height = 25;
    public float cellSize = 4f;
    public float wallHeight = 3f;
    public float wallThickness = 0.4f;
    public float floorThickness = 0.5f;
    public float ceilingThickness = 0.5f;

    [Header("Точки патрулирования врага")]
    public bool generatePatrolPoints = true;
    [Tooltip("Необязательно: если не задан, создастся пустой объект с EnemyPatrolPoint")]
    public EnemyPatrolPoint patrolPointPrefab;
    [Tooltip("Минимальное расстояние между точками в клетках")]
    [Min(1)] public int patrolPointSpacing = 3;
    public float patrolPointYOffset = 0.1f;

    public List<EnemyPatrolPoint> PatrolPoints { get; private set; } = new List<EnemyPatrolPoint>();

    [Header("Комнаты")]
    public int roomAttempts = 30;
    public Vector2Int roomSizeMin = new Vector2Int(2, 2);
    public Vector2Int roomSizeMax = new Vector2Int(5, 5);

    [Header("Двери и ключи")]
    [Min(0)] public int doorCount = 3;
    [Tooltip("Префаб двери со скриптом DoorController")]
    public DoorController doorPrefab;
    [Tooltip("Смещение двери по Y (0 — если pivot префаба снизу)")]
    public float doorYOffset = 0f;
    [Tooltip("Префаб ключа со скриптом DoorKey")]
    public DoorKey keyPrefab;
    [Tooltip("Высота спавна ключа над полом")]
    public float keySpawnHeight = 1f;

    [Header("Seed")]
    public bool useRandomSeed = true;
    public int seed = 12345;
    [SerializeField] int currentSeed;
    public int CurrentSeed => currentSeed;

    [Header("Материалы (необязательно)")]
    public Material floorMaterial;
    public Material ceilingMaterial;
    public Material wallMaterial;
    public Material markerMaterial;

    [Header("Прочее")]
    [Tooltip("Склеить все стены в один меш")]
    public bool combineWalls = true;

    [SerializeField, HideInInspector] Transform root;
    public Transform StartPoint { get; private set; }
    public Transform ExitPoint { get; private set; }

    public NavMeshSurface NavMeshSurface { get; private set; }

    struct Edge { public int a, b, wx, wy; public bool vertical; }
    struct DoorInfo { public int a, b; }

    int N;
    bool[,] vWall;
    bool[,] hWall;
    int[,] roomId;
    List<RectInt> rooms;
    System.Random rng;
    int[] uf;
    int startCell, exitCell;
    readonly List<DoorInfo> doors = new List<DoorInfo>();
    readonly List<int> keyCells = new List<int>();
    readonly Dictionary<long, int> doorByEdge = new Dictionary<long, int>();

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    #region Публичный API
    [ContextMenu("Generate Maze")]
    public void Generate()
    {
        Clear();

        currentSeed = useRandomSeed ? System.Environment.TickCount : seed;
        rng = new System.Random(currentSeed);
        N = width * height;

        InitGrid();
        PlaceRooms();
        CarvePassages();
        ChooseStartAndExit(out List<int> path);
        PlaceDoorsAndKeys(path);

        root = new GameObject("Maze").transform;
        root.SetParent(transform, false);
        root.localPosition = new Vector3(-width * cellSize * 0.5f, 0f, -height * cellSize * 0.5f);

        BuildWalls();
        BuildFloorAndCeiling();
        BuildDoors();
        BuildKeys();

        BuildStartAndExit();
        BuildPatrolPoints();

#if UNITY_EDITOR
        if (!Application.isPlaying)
            Undo.RegisterCreatedObjectUndo(root.gameObject, "Generate Maze");
#endif
        Debug.Log($"[Maze] Готово. Seed={currentSeed}, комнат={rooms.Count}, дверей={doors.Count}, ключей={keyCells.Count}", this);
    }

    [ContextMenu("Clear Maze")]
    public void Clear()
    {
        if (root == null)
        {
            var found = transform.Find("Maze");
            if (found != null) root = found;
        }
        if (root == null) return;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Undo.DestroyObjectImmediate(root.gameObject);
            root = null;
            return;
        }
#endif
        Destroy(root.gameObject);
        root = null;
    }
    #endregion

    #region Логика лабиринта
    int Id(int x, int y) => y * width + x;

    void InitGrid()
    {
        vWall = new bool[width + 1, height];
        hWall = new bool[width, height + 1];
        for (int x = 0; x <= width; x++) for (int y = 0; y < height; y++) vWall[x, y] = true;
        for (int x = 0; x < width; x++) for (int y = 0; y <= height; y++) hWall[x, y] = true;

        roomId = new int[width, height];
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) roomId[x, y] = -1;

        doors.Clear();
        keyCells.Clear();
        doorByEdge.Clear();
    }

    void PlaceRooms()
    {
        rooms = new List<RectInt>();
        for (int i = 0; i < roomAttempts; i++)
        {
            int rw = Mathf.Clamp(rng.Next(roomSizeMin.x, roomSizeMax.x + 1), 1, width - 2);
            int rh = Mathf.Clamp(rng.Next(roomSizeMin.y, roomSizeMax.y + 1), 1, height - 2);
            int rx = rng.Next(0, width - rw + 1);
            int ry = rng.Next(0, height - rh + 1);

            var r = new RectInt(rx, ry, rw, rh);
            var grown = new RectInt(rx - 1, ry - 1, rw + 2, rh + 2);
            bool ok = true;
            foreach (var o in rooms) if (grown.Overlaps(o)) { ok = false; break; }
            if (!ok) continue;
            rooms.Add(r);
        }

        for (int i = 0; i < rooms.Count; i++)
        {
            var r = rooms[i];
            for (int x = r.xMin; x < r.xMax; x++)
                for (int y = r.yMin; y < r.yMax; y++)
                {
                    roomId[x, y] = i;
                    if (x > r.xMin) vWall[x, y] = false;
                    if (y > r.yMin) hWall[x, y] = false;
                }
        }
    }

    int Find(int a) { while (uf[a] != a) { uf[a] = uf[uf[a]]; a = uf[a]; } return a; }
    bool Union(int a, int b)
    {
        a = Find(a); b = Find(b);
        if (a == b) return false;
        uf[a] = b;
        return true;
    }

    void CarvePassages()
    {
        uf = new int[N];
        for (int i = 0; i < N; i++) uf[i] = i;

        foreach (var r in rooms)
        {
            int first = Id(r.xMin, r.yMin);
            for (int x = r.xMin; x < r.xMax; x++)
                for (int y = r.yMin; y < r.yMax; y++)
                    Union(first, Id(x, y));
        }

        var edges = new List<Edge>();
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (x < width - 1) edges.Add(new Edge { a = Id(x, y), b = Id(x + 1, y), vertical = true, wx = x + 1, wy = y });
                if (y < height - 1) edges.Add(new Edge { a = Id(x, y), b = Id(x, y + 1), vertical = false, wx = x, wy = y + 1 });
            }
        Shuffle(edges);

        foreach (var e in edges)
        {
            if (!Union(e.a, e.b)) continue;
            if (e.vertical) vWall[e.wx, e.wy] = false;
            else hWall[e.wx, e.wy] = false;
        }
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    void GetOpen(int id, List<int> buf)
    {
        buf.Clear();
        int x = id % width, y = id / width;
        if (x > 0 && !vWall[x, y]) buf.Add(id - 1);
        if (x < width - 1 && !vWall[x + 1, y]) buf.Add(id + 1);
        if (y > 0 && !hWall[x, y]) buf.Add(id - width);
        if (y < height - 1 && !hWall[x, y + 1]) buf.Add(id + width);
    }

    long EdgeKey(int a, int b) => a < b ? (long)a * N + b : (long)b * N + a;

    int[] Bfs(int start, int blockFrom, out int[] parent)
    {
        var dist = new int[N];
        parent = new int[N];
        for (int i = 0; i < N; i++) { dist[i] = -1; parent[i] = -1; }

        var q = new Queue<int>();
        var buf = new List<int>(4);
        dist[start] = 0;
        q.Enqueue(start);

        while (q.Count > 0)
        {
            int c = q.Dequeue();
            GetOpen(c, buf);
            for (int i = 0; i < buf.Count; i++)
            {
                int n = buf[i];
                if (dist[n] >= 0) continue;
                if (blockFrom != int.MaxValue && doorByEdge.TryGetValue(EdgeKey(c, n), out int di) && di >= blockFrom) continue;
                dist[n] = dist[c] + 1;
                parent[n] = c;
                q.Enqueue(n);
            }
        }
        return dist;
    }

    void ChooseStartAndExit(out List<int> path)
    {
        startCell = Id(0, 0);
        var dist = Bfs(startCell, int.MaxValue, out int[] parent);

        exitCell = startCell;
        for (int i = 0; i < N; i++) if (dist[i] > dist[exitCell]) exitCell = i;

        path = new List<int>();
        for (int c = exitCell; c != -1; c = parent[c]) path.Add(c);
        path.Reverse();
    }

    void PlaceDoorsAndKeys(List<int> path)
    {
        var cand = new List<int>();
        for (int i = 0; i < path.Count - 1; i++)
        {
            int a = path[i], b = path[i + 1];
            int ra = roomId[a % width, a / width], rb = roomId[b % width, b / width];
            if (ra < 0 || rb < 0 || ra != rb) cand.Add(i);
        }

        int count = Mathf.Min(doorCount, cand.Count);
        var chosen = new List<int>();
        for (int d = 0; d < count; d++)
        {
            float target = (d + 1f) * (path.Count - 1) / (count + 1);
            int best = -1; float bestDelta = float.MaxValue;
            foreach (int c in cand)
            {
                if (chosen.Contains(c)) continue;
                float delta = Mathf.Abs(c - target);
                if (delta < bestDelta) { bestDelta = delta; best = c; }
            }
            if (best >= 0) chosen.Add(best);
        }
        chosen.Sort();

        for (int d = 0; d < chosen.Count; d++)
        {
            int a = path[chosen[d]], b = path[chosen[d] + 1];
            doors.Add(new DoorInfo { a = a, b = b });
            doorByEdge[EdgeKey(a, b)] = d;
        }

        var used = new HashSet<int> { startCell, exitCell };
        int[] prevDist = null;
        for (int d = 0; d < doors.Count; d++)
        {
            var dist = Bfs(startCell, d, out _);

            var pool = new List<int>();
            for (int c = 0; c < N; c++)
                if (dist[c] >= 0 && !used.Contains(c) && (prevDist == null || prevDist[c] < 0)) pool.Add(c);
            if (pool.Count == 0)
                for (int c = 0; c < N; c++)
                    if (dist[c] >= 0 && !used.Contains(c)) pool.Add(c);

            int cell = pool[rng.Next(pool.Count)];
            keyCells.Add(cell);
            used.Add(cell);
            prevDist = dist;
        }
    }
    #endregion

    #region Построение геометрии (ProBuilder) и спавн префабов
    Vector3 CellCenter(int id) => new Vector3((id % width + 0.5f) * cellSize, 0f, (id / width + 0.5f) * cellSize);

    ProBuilderMesh Cube(string objName, Vector3 center, Vector3 size, Material mat, Transform parent)
    {
        var pb = ShapeGenerator.GenerateCube(PivotLocation.Center, size);
        pb.name = objName;
        pb.transform.SetParent(parent, false);
        pb.transform.localPosition = center;
        if (mat != null) pb.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return pb;
    }

    T SpawnPrefab<T>(T prefab, Transform parent) where T : Component
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            return (T)PrefabUtility.InstantiatePrefab(prefab, parent);
#endif
        return Instantiate(prefab, parent);
    }

    static void SetColor(GameObject go, Color c)
    {
        var r = go.GetComponent<Renderer>();
        if (r == null) return;
        var mpb = new MaterialPropertyBlock();
        r.GetPropertyBlock(mpb);
        mpb.SetColor(BaseColorId, c);
        mpb.SetColor(ColorId, c);
        r.SetPropertyBlock(mpb);
    }

    void BuildFloorAndCeiling()
    {
        float w = width * cellSize + wallThickness;
        float d = height * cellSize + wallThickness;

        var floor = Cube("Floor", new Vector3(width * cellSize * 0.5f, -floorThickness * 0.5f, height * cellSize * 0.5f),
            new Vector3(w, floorThickness, d), floorMaterial, root);
        floor.gameObject.AddComponent<BoxCollider>();
        NavMeshSurface = floor.AddComponent<NavMeshSurface>();
        NavMeshSurface.BuildNavMesh();

        var ceiling = Cube("Ceiling", new Vector3(width * cellSize * 0.5f, wallHeight + ceilingThickness * 0.5f, height * cellSize * 0.5f),
            new Vector3(w, ceilingThickness, d), ceilingMaterial, root);
        ceiling.gameObject.AddComponent<BoxCollider>();
    }

    void BuildWalls()
    {
        var list = new List<ProBuilderMesh>();
        float t = wallThickness, h = wallHeight, cs = cellSize;

        for (int x = 0; x <= width; x++)
            for (int y = 0; y < height; y++)
                if (vWall[x, y])
                    list.Add(Cube($"Wall_V_{x}_{y}", new Vector3(x * cs, h * 0.5f, (y + 0.5f) * cs),
                        new Vector3(t, h, cs + t), wallMaterial, root));

        for (int x = 0; x < width; x++)
            for (int y = 0; y <= height; y++)
                if (hWall[x, y])
                    list.Add(Cube($"Wall_H_{x}_{y}", new Vector3((x + 0.5f) * cs, h * 0.5f, y * cs),
                        new Vector3(cs + t, h, t), wallMaterial, root));

        if (combineWalls && list.Count > 1)
        {
            var result = CombineMeshes.Combine(list, list[0]);
            for (int i = 1; i < list.Count; i++) DestroyImmediateSafe(list[i].gameObject);

            var walls = result[0];
            walls.name = "Walls";
            walls.ToMesh();
            walls.Refresh();
            if (wallMaterial != null) walls.GetComponent<MeshRenderer>().sharedMaterial = wallMaterial;
            var mc = walls.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = walls.GetComponent<MeshFilter>().sharedMesh;
        }
        else
        {
            foreach (var pb in list) pb.gameObject.AddComponent<BoxCollider>();
        }
    }

    void BuildDoors()
    {
        if (doorPrefab == null)
        {
            Debug.LogWarning("[Maze] Не назначен doorPrefab — двери не созданы.", this);
            return;
        }

        var parent = new GameObject("Doors").transform;
        parent.SetParent(root, false);

        for (int i = 0; i < doors.Count; i++)
        {
            int a = doors[i].a, b = doors[i].b;
            Vector3 pos = (CellCenter(a) + CellCenter(b)) * 0.5f + Vector3.up * doorYOffset;
            bool vertical = Mathf.Abs(a % width - b % width) == 1;

            DoorController door = SpawnPrefab(doorPrefab, parent);
            door.name = $"Door_{i}";
            door.SetKey($"key_{i}");
            door.transform.localPosition = pos;
            door.transform.localRotation = vertical ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
        }
    }

    void BuildPatrolPoints()
    {
        PatrolPoints.Clear();
        if (!generatePatrolPoints) return;

        var parent = new GameObject("PatrolPoints").transform;
        parent.SetParent(root, false);

        var placed = new List<Vector2>();
        float minDistSqr = patrolPointSpacing * patrolPointSpacing;
        int index = 0;

        void CreatePoint(Vector3 localPos)
        {
            EnemyPatrolPoint pt;
            if (patrolPointPrefab != null)
            {
                pt = SpawnPrefab(patrolPointPrefab, parent);
            }
            else
            {
                var go = new GameObject();
                go.transform.SetParent(parent, false);
                pt = go.AddComponent<EnemyPatrolPoint>();
            }

            pt.name = $"PatrolPoint_{index++}";
            pt.transform.localPosition = localPos;
            PatrolPoints.Add(pt);
        }

        bool IsFarEnough(Vector2 gridPos)
        {
            for (int i = 0; i < placed.Count; i++)
                if ((placed[i] - gridPos).sqrMagnitude < minDistSqr)
                    return false;
            return true;
        }

        foreach (var r in rooms)
        {
            Vector2 centerGrid = new Vector2((r.xMin + r.xMax) * 0.5f, (r.yMin + r.yMax) * 0.5f);
            Vector3 localPos = new Vector3(centerGrid.x * cellSize, patrolPointYOffset, centerGrid.y * cellSize);
            CreatePoint(localPos);
            placed.Add(centerGrid);
        }

        var priorityCells = new List<int>();
        var regularCells = new List<int>();
        var buf = new List<int>(4);

        for (int c = 0; c < N; c++)
        {
            int x = c % width, y = c / width;
            if (roomId[x, y] >= 0) continue;

            GetOpen(c, buf);
            if (buf.Count != 2) priorityCells.Add(c);
            else regularCells.Add(c);
        }

        Shuffle(priorityCells);
        Shuffle(regularCells);

        void ProcessCells(List<int> cells)
        {
            foreach (int c in cells)
            {
                Vector2 gridPos = new Vector2(c % width + 0.5f, c / width + 0.5f);
                if (!IsFarEnough(gridPos)) continue;

                CreatePoint(CellCenter(c) + Vector3.up * patrolPointYOffset);
                placed.Add(gridPos);
            }
        }

        ProcessCells(priorityCells);
        ProcessCells(regularCells);
    }

    void BuildKeys()
    {
        if (keyPrefab == null)
        {
            Debug.LogWarning("[Maze] Не назначен keyPrefab — ключи не созданы.", this);
            return;
        }

        var parent = new GameObject("Keys").transform;
        parent.SetParent(root, false);

        for (int i = 0; i < keyCells.Count; i++)
        {
            Vector3 pos = CellCenter(keyCells[i]) + Vector3.up * keySpawnHeight;

            DoorKey key = SpawnPrefab(keyPrefab, parent);
            key.name = $"Key_{i}";
            key.SetKey($"key_{i}");
            key.transform.localPosition = pos;
            key.transform.localRotation = Quaternion.identity;
        }
    }

    void BuildStartAndExit()
    {
        float pad = cellSize * 0.6f;

        var startGo = new GameObject("Start");
        startGo.transform.SetParent(root, false);
        startGo.transform.localPosition = CellCenter(startCell);
        StartPoint = startGo.transform;
        var startPad = Cube("StartPad", Vector3.up * 0.03f, new Vector3(pad, 0.06f, pad), markerMaterial, startGo.transform);
        SetColor(startPad.gameObject, new Color(0.2f, 1f, 0.3f));
        startGo.AddComponent<SpawnPoint>().SetEntity(SpawnEntityType.Player);

        var exitGo = new GameObject("Exit");
        exitGo.transform.SetParent(root, false);
        exitGo.transform.localPosition = CellCenter(exitCell);
        ExitPoint = exitGo.transform;
        var exitPad = Cube("ExitPad", Vector3.up * 0.03f, new Vector3(pad, 0.06f, pad), markerMaterial, exitGo.transform);
        SetColor(exitPad.gameObject, new Color(1f, 0.25f, 0.2f));

        var bc = exitGo.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.center = Vector3.up * wallHeight * 0.5f;
        bc.size = new Vector3(pad, wallHeight, pad);
        exitGo.AddComponent<SpawnPoint>().SetEntity(SpawnEntityType.Enemy);
        exitGo.AddComponent<MazeExit>();
    }

    static void DestroyImmediateSafe(Object o)
    {
        if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
    }
    #endregion
}