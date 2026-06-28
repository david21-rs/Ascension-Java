using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    [Header("Room Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private int minEnemies = 5;
    [SerializeField] private int maxEnemies = 9;
    [SerializeField] private float spawnRadius = 8f;

    [Header("Spawn Quality")]
    [SerializeField] private float minEnemySpacing = 2.5f;
    [SerializeField] private float entrySafeRadius = 4f;
    [SerializeField] private float exitSafeRadius = 3f;
    [SerializeField] private float enemySpawnHeight = 0.5f;
    [SerializeField] private int maxSpawnAttempts = 48;

    [Header("Doors")]
    [SerializeField] private GameObject[] doors;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] enemySpawnPoints;

    private readonly HashSet<GameObject> trackedEnemies = new HashSet<GameObject>();
    private readonly List<Vector3> usedSpawnPositions = new List<Vector3>();
    private HashSet<long> reachableCells;

    private bool roomCleared;
    private bool roomStarted;
    private bool isQuizRoom;
    private Vector3 entryPoint;
    private Vector3 exitPoint;
    private float playableRadius;
    private bool hasConfiguredBounds;
    private RoomLayout roomLayout;

    private bool spawnBossElite;
    private bool spawnRoomFragment;
    private int roomFragmentValue = 5;
    private string introCodexId;
    private bool isBossRoom;
    private int tierIndex;
    private int roomInTier;
    private bool isShuttingDown;

    public bool IsRoomCleared => roomCleared;
    public bool IsCombatRoom => !isQuizRoom;
    public bool IsBossRoom => isBossRoom;
    public int TierIndex => tierIndex;
    public int RoomInTier => roomInTier;
    public bool IsShuttingDown => isShuttingDown;

    public void PrepareForDestroy()
    {
        isShuttingDown = true;
        roomCleared = true;
        trackedEnemies.Clear();
    }

    void OnDestroy()
    {
        isShuttingDown = true;
        EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;
    }

    public void ConfigureDoors(GameObject[] doorBlockers)
    {
        doors = doorBlockers;
    }

    public void ConfigureAsQuizRoom()
    {
        isQuizRoom = true;
        roomCleared = false;
        roomStarted = true;
    }

    public void ConfigureLayout(RoomLayout layout)
    {
        roomLayout = layout;
        if (layout == null)
            return;

        exitPoint = transform.position + new Vector3(0f, 0f, layout.halfDepth);
        playableRadius = layout.PlayableRadius;
        hasConfiguredBounds = true;
    }

    public void ConfigureEncounter(RoomEncounterConfig config, Vector3 playerEntryPoint)
    {
        if (config == null)
            return;

        enemyPrefabs = config.enemyPrefabs;
        minEnemies = config.minEnemies;
        maxEnemies = config.maxEnemies;
        entryPoint = playerEntryPoint;
        isBossRoom = config.isBossRoom;
        introCodexId = config.introCodexId;
        spawnBossElite = config.spawnBossElite;
        spawnRoomFragment = config.spawnRoomFragment;
        roomFragmentValue = config.roomFragmentValue;
        tierIndex = config.tierIndex;
        roomInTier = config.roomInTier;
    }

    public void DevResetForSkip()
    {
        isShuttingDown = false;
        roomCleared = false;
        roomStarted = false;
        trackedEnemies.RemoveWhere(e => e == null);

        foreach (GameObject enemy in new List<GameObject>(trackedEnemies))
        {
            if (enemy != null) Destroy(enemy);
        }
        trackedEnemies.Clear();
        usedSpawnPositions.Clear();

        ConcurrentModificationEnemy[] cmEnemies = GetComponentsInChildren<ConcurrentModificationEnemy>(true);
        foreach (ConcurrentModificationEnemy cm in cmEnemies)
        {
            if (cm != null) Destroy(cm.gameObject);
        }

        CMClone[] clones = Object.FindObjectsByType<CMClone>(FindObjectsSortMode.None);
        foreach (CMClone clone in clones)
        {
            if (clone == null || clone.ParentEnemy == null) continue;
            if (clone.ParentEnemy.transform.IsChildOf(transform))
                Destroy(clone.gameObject);
        }
    }

    public void StartRoom()
    {
        if (roomStarted || isQuizRoom || isShuttingDown)
            return;

        roomStarted = true;
        GameplayStateManager.ForceClearWorldPause();
        UnlockIntroCodexIfNeeded();
        CloseDoors();
        SpawnRoomFragmentPickup();
        SpawnEnemies();
    }

    private void SpawnRoomFragmentPickup()
    {
        if (!spawnRoomFragment) return;
        spawnRoomFragment = false;

        float radius = hasConfiguredBounds ? playableRadius : spawnRadius;
        Vector3 desired = transform.position + new Vector3(
            Random.Range(-radius * 0.35f, radius * 0.35f),
            enemySpawnHeight,
            Random.Range(-radius * 0.35f, radius * 0.35f));

        Vector3 spawnPos = desired;
        if (!TryGetValidatedSpawnNear(desired, Mathf.Max(radius * 0.5f, 3f), out spawnPos))
            spawnPos = entryPoint + Vector3.up * 0.35f;

        FragmentSpawner.SpawnPickup(spawnPos, roomFragmentValue);
    }

    private void UnlockIntroCodexIfNeeded()
    {
        if (string.IsNullOrEmpty(introCodexId)) return;
        CodexManager.Instance?.UnlockEntry(introCodexId);
        RunManager.Instance?.RecordEncounter(introCodexId);
    }

    public void MarkClearedForTransition()
    {
        if (roomCleared) return;
        roomCleared = true;
        OpenDoors();
    }

    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy == null) return;
        EnemyPhysicsBootstrap.Ensure(enemy);
        trackedEnemies.Add(enemy);

        string enemyId = EnemyRegistry.GetJournalId(enemy);
        if (!string.IsNullOrEmpty(enemyId))
            RunManager.Instance?.RecordEncounter(enemyId);

        RoomEnemyLink link = enemy.GetComponent<RoomEnemyLink>();
        if (link == null)
            link = enemy.AddComponent<RoomEnemyLink>();
        link.Bind(this);

        if (!enemy.CompareTag("Enemy"))
            enemy.tag = "Enemy";
    }

    public bool TryGetValidatedSpawnNear(Vector3 desired, float searchRadius, out Vector3 position)
    {
        EnsureReachableCells();
        return SpawnValidator.TryFindNearPosition(
            desired,
            transform.position,
            roomLayout,
            entryPoint,
            exitPoint,
            entrySafeRadius,
            exitSafeRadius,
            minEnemySpacing,
            usedSpawnPositions,
            reachableCells,
            searchRadius,
            maxSpawnAttempts,
            out position);
    }

    public void NotifyEnemyRemoved(RoomEnemyLink link)
    {
        if (isShuttingDown) return;

        if (link != null)
            trackedEnemies.Remove(link.gameObject);

        if (!roomStarted || roomCleared || isQuizRoom)
            return;

        RequestClearCheck();
    }

    void OnEnable()
    {
        if (!isShuttingDown)
            EnemyEvents.OnEnemyKilled += HandleEnemyKilled;
    }

    void OnDisable() => EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;

    void Update()
    {
        if (isShuttingDown || roomCleared)
        {
            if (roomCleared)
                EnsureDoorsOpen();
            return;
        }

        if (!roomStarted || isQuizRoom) return;
        if (!AnyEnemiesAlive())
            OnRoomCleared();
    }

    private void HandleEnemyKilled(GameObject enemy)
    {
        if (isShuttingDown || !roomStarted || roomCleared || isQuizRoom) return;
        if (enemy == null || !BelongsToRoom(enemy)) return;

        trackedEnemies.Remove(enemy);
        if (!AnyEnemiesAlive())
            OnRoomCleared();
        else
            RequestClearCheck();
    }

    private void RequestClearCheck()
    {
        if (isShuttingDown) return;

        if (!isActiveAndEnabled)
        {
            trackedEnemies.RemoveWhere(e => e == null);
            if (!roomCleared && roomStarted && !isQuizRoom && !AnyEnemiesAlive())
                OnRoomCleared();
            return;
        }

        StartCoroutine(CheckClearNextFrame());
    }

    private bool BelongsToRoom(GameObject enemy)
    {
        if (enemy.transform.IsChildOf(transform))
            return true;

        RoomEnemyLink link = enemy.GetComponent<RoomEnemyLink>();
        return link != null && link.OwnerRoom == this;
    }

    private IEnumerator CheckClearNextFrame()
    {
        yield return null;
        trackedEnemies.RemoveWhere(e => e == null);
        if (!roomCleared && roomStarted && !isQuizRoom && !AnyEnemiesAlive())
            OnRoomCleared();
    }

    private bool AnyEnemiesAlive()
    {
        trackedEnemies.RemoveWhere(e => e == null || !e.activeInHierarchy || !EnemyRegistry.IsEnemyAlive(e));

        foreach (GameObject enemy in trackedEnemies)
        {
            if (EnemyRegistry.IsEnemyAlive(enemy))
                return true;
        }

        RoomEnemyLink[] links = Object.FindObjectsByType<RoomEnemyLink>(FindObjectsSortMode.None);
        foreach (RoomEnemyLink link in links)
        {
            if (link == null || link.OwnerRoom != this) continue;
            if (!link.gameObject.activeInHierarchy) continue;
            if (EnemyRegistry.IsEnemyAlive(link.gameObject))
                return true;
        }

        CMClone[] clones = Object.FindObjectsByType<CMClone>(FindObjectsSortMode.None);
        foreach (CMClone clone in clones)
        {
            if (clone == null || !clone.gameObject.activeInHierarchy) continue;
            if (clone.ParentEnemy == null || clone.ParentEnemy.IsDead) continue;
            if (clone.ParentEnemy.transform.IsChildOf(transform))
                return true;
        }

        return false;
    }

    private static bool HasLivingEnemyComponent(GameObject obj) => EnemyRegistry.IsEnemyAlive(obj);

    private void EnsureReachableCells()
    {
        if (reachableCells != null)
            return;

        reachableCells = SpawnValidator.ComputeReachableCells(transform.position, roomLayout, entryPoint);
    }

    private void SpawnEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning($"No enemies assigned to {name}. Auto-clearing.");
            OnRoomCleared();
            return;
        }

        EnsureReachableCells();

        int enemyCount = Random.Range(
            Mathf.Min(minEnemies, maxEnemies),
            Mathf.Max(minEnemies, maxEnemies) + 1);
        usedSpawnPositions.Clear();
        trackedEnemies.Clear();

        for (int i = 0; i < enemyCount; i++)
        {
            GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            if (enemyPrefab == null)
            {
                Debug.LogError($"CRITICAL: Empty enemy prefab slot in {name}. Skipping spawn.");
                continue;
            }

            if (enemyPrefab.GetComponent<DeadLockEnemy>() != null)
            {
                if (!TryGetSpawnPosition(out Vector3 pairCenter))
                    continue;
                DeadLockPairController pair = DeadLockEnemy.SpawnPair(pairCenter, transform, enemyPrefab);
                if (pair.A != null) RegisterEnemy(pair.A.gameObject);
                if (pair.B != null) RegisterEnemy(pair.B.gameObject);
                usedSpawnPositions.Add(pairCenter);
                continue;
            }

            if (!TryGetSpawnPosition(out Vector3 spawnPos))
            {
                Debug.LogWarning($"{name}: Could not find a clean spawn position for enemy {i + 1}.");
                continue;
            }

            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, transform);
            enemy.SetActive(true);
            enemy.transform.localScale = Vector3.one;

            if (isBossRoom && spawnBossElite && i == 0)
            {
                BossEliteModifier elite = enemy.AddComponent<BossEliteModifier>();
                elite.Apply();
            }

            RegisterEnemy(enemy);
            usedSpawnPositions.Add(spawnPos);
        }

        if (trackedEnemies.Count == 0)
        {
            Debug.LogWarning($"{name}: No enemies spawned. Auto-clearing.");
            OnRoomCleared();
        }
    }

    private bool TryGetSpawnPosition(out Vector3 spawnPosition)
    {
        if (enemySpawnPoints != null && enemySpawnPoints.Length > 0)
        {
            List<Transform> validPoints = new List<Transform>();
            foreach (Transform spawnPoint in enemySpawnPoints)
            {
                if (spawnPoint == null) continue;
                Vector3 candidate = spawnPoint.position;
                candidate.y = enemySpawnHeight;
                if (SpawnValidator.IsValidSpawnPosition(
                        candidate, transform.position, roomLayout, entryPoint, exitPoint,
                        entrySafeRadius, exitSafeRadius, minEnemySpacing, usedSpawnPositions, reachableCells))
                {
                    validPoints.Add(spawnPoint);
                }
            }

            if (validPoints.Count > 0)
            {
                Transform chosen = validPoints[Random.Range(0, validPoints.Count)];
                spawnPosition = chosen.position;
                spawnPosition.y = enemySpawnHeight;
                return true;
            }
        }

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector3 candidate = SampleCandidatePosition();
            if (SpawnValidator.IsValidSpawnPosition(
                    candidate, transform.position, roomLayout, entryPoint, exitPoint,
                    entrySafeRadius, exitSafeRadius, minEnemySpacing, usedSpawnPositions, reachableCells))
            {
                spawnPosition = candidate;
                return true;
            }
        }

        spawnPosition = transform.position + new Vector3(0f, enemySpawnHeight, 0f);
        return false;
    }

    private Vector3 SampleCandidatePosition()
    {
        Vector3 roomCenter = transform.position;

        if (hasConfiguredBounds)
        {
            Vector2 randomCircle = Random.insideUnitCircle * playableRadius;
            return new Vector3(
                roomCenter.x + randomCircle.x,
                enemySpawnHeight,
                roomCenter.z + randomCircle.y);
        }

        Vector2 fallbackCircle = Random.insideUnitCircle * spawnRadius;
        return new Vector3(
            roomCenter.x + fallbackCircle.x,
            enemySpawnHeight,
            roomCenter.z + fallbackCircle.y);
    }

    private void OnRoomCleared()
    {
        if (roomCleared || isShuttingDown) return;
        roomCleared = true;
        OpenDoors();
        AudioManager.Instance?.PlayRoomClear();
        RunManager.Instance?.NotifyRoomCleared(this);
        Debug.Log($"{name} cleared. Exit opened.");
    }

    private void EnsureDoorsOpen()
    {
        if (doors == null) return;
        foreach (GameObject door in doors)
        {
            if (door == null) continue;
            if (door.activeSelf)
                SetDoorOpen(door);
        }
    }

    private void CloseDoors()
    {
        if (doors == null) return;
        foreach (GameObject door in doors)
        {
            if (door != null)
                SetDoorClosed(door);
        }
    }

    private void OpenDoors()
    {
        if (doors == null) return;
        foreach (GameObject door in doors)
        {
            if (door != null)
                SetDoorOpen(door);
        }
    }

    private static void SetDoorClosed(GameObject door)
    {
        door.SetActive(true);
        Collider col = door.GetComponent<Collider>();
        if (col != null)
            col.enabled = true;
    }

    private static void SetDoorOpen(GameObject door)
    {
        Collider col = door.GetComponent<Collider>();
        if (col != null)
            col.enabled = false;
        door.SetActive(false);
    }
}
