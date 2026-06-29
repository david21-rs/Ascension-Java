using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-200)]
public class ProceduralDungeonGenerator : MonoBehaviour
{
    [Header("Generation")]
    [SerializeField] private int seed = 0;
    [SerializeField] private bool disableHandPlacedRooms = true;

    [Header("Enemies")]
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Visuals")]
    [SerializeField] private Material floorMaterial;
    [SerializeField] private Material wallMaterial;

    [Header("Placement")]
    [SerializeField] private Transform avoidTransform;
    [SerializeField] private Vector3 dungeonWorldOffset = new Vector3(0f, 0f, 60f);
    [SerializeField] private float avoidMargin = 15f;

    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 firstRoomPlayerOffset = new Vector3(0f, 0f, -2f);

    private readonly List<RuntimeRoomBuilder.BuiltRoom> builtRooms = new List<RuntimeRoomBuilder.BuiltRoom>();
    private System.Random encounterRandom;
    private bool firstRoomTriggerActivated;
    private int totalTiers;
    private Coroutine generateRoutine;

    public static bool IsGenerating { get; private set; }
    public static bool IsClearing { get; private set; }
    public static bool IsBusy => IsGenerating || IsClearing;

    public IReadOnlyList<RuntimeRoomBuilder.BuiltRoom> BuiltRooms => builtRooms;
    public int CurrentSeed { get; private set; }
    public static int CurrentRunSeed { get; private set; }
    public int TotalTiers => totalTiers;

    void Awake()
    {
        // Legacy room cleanup happens when a run is generated, not on scene load.
    }

    [ContextMenu("Generate Run")]
    public void GenerateRun()
    {
        if (generateRoutine != null)
            StopCoroutine(generateRoutine);

        generateRoutine = StartCoroutine(GenerateRunRoutine());
    }

    public IEnumerator GenerateRunAndWait()
    {
        GenerateRun();
        while (IsGenerating)
            yield return null;
    }

    private IEnumerator GenerateRunRoutine()
    {
        IsGenerating = true;

        ClearGeneratedRooms();
        yield return null;

        if (disableHandPlacedRooms)
            RemoveLegacyHandPlacedRooms();

        CurrentSeed = seed == 0 ? Random.Range(1, int.MaxValue) : seed;
        CurrentRunSeed = CurrentSeed;
        encounterRandom = new System.Random(CurrentSeed);
        Random.InitState(CurrentSeed);

        // Build the full 12-enemy roster from the factory, but keep any authored
        // prefabs assigned in the inspector so enemies keep their designed visuals.
        GameObject[] assignedPrefabs = enemyPrefabs;
        GameObject[] factoryPrefabs = EnemyPrefabFactory.GetAllEnemyPrefabs();
        if (factoryPrefabs != null && factoryPrefabs.Length > 0)
            enemyPrefabs = EnemyPrefabFactory.MergeAssignedPrefabs(assignedPrefabs, factoryPrefabs);

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("ProceduralDungeonGenerator: No enemy prefabs available. Cannot generate run.");
            IsGenerating = false;
            generateRoutine = null;
            yield break;
        }

        totalTiers = DungeonTierPlanner.GetTierCount(enemyPrefabs.Length);
        Vector3 runOrigin = GetDungeonOrigin();
        float nextRoomStartZ = 0f;
        int globalRoomIndex = 0;
        int globalCombatIndex = 0;

        Debug.Log($"Generating tiered run seed {CurrentSeed}, {totalTiers} tier(s), {enemyPrefabs.Length} enemy types.");

        QuizManager.Instance?.ClearRuntimeQuizzes();

        for (int tier = 0; tier < totalTiers; tier++)
        {
            DungeonTierPlan plan = DungeonTierPlanner.GetTierPlan(tier, enemyPrefabs);

            for (int roomInTier = 0; roomInTier < DungeonTierPlanner.CombatRoomsPerTier; roomInTier++)
            {
                RoomEncounterPhase phase = DungeonTierPlanner.GetPhase(roomInTier);
                bool isBoss = phase == RoomEncounterPhase.Boss;
                bool isLastRoomOverall = tier == totalTiers - 1 && isBoss;
                bool hasNorthExit = !isLastRoomOverall;

                RoomBiomeTheme biome = RoomLayoutGenerator.GetBiomeForTierRoom(plan, roomInTier);
                RoomLayout layout = RoomLayoutGenerator.GenerateThemed(
                    encounterRandom, globalRoomIndex, biome, phase, isBoss);

                Vector3 roomCenter = runOrigin + new Vector3(0f, 0f, nextRoomStartZ + layout.halfDepth);
                RuntimeRoomBuilder.BuiltRoom combatRoom = RuntimeRoomBuilder.CreateCombatRoom(
                    transform,
                    $"T{tier + 1}_Room_{roomInTier + 1}_{phase}",
                    roomCenter,
                    layout,
                    builtRooms.Count > 0,
                    hasNorthExit,
                    floorMaterial,
                    wallMaterial);

                RoomEncounterConfig encounter = BuildTierEncounter(plan, roomInTier, tier);
                encounter.spawnRoomFragment = globalCombatIndex % 2 == 0;
                encounter.roomFragmentValue = 4 + tier * 2;
                combatRoom.room.ConfigureEncounter(encounter, combatRoom.entrySpawnPoint.position);
                builtRooms.Add(combatRoom);
                globalRoomIndex++;
                globalCombatIndex++;

                nextRoomStartZ = roomCenter.z + layout.halfDepth + RuntimeRoomBuilder.CorridorLength;
                yield return null;

                if (DungeonTierPlanner.ShouldInsertQuizAfterRoom(roomInTier))
                {
                    string quizSlotId = DungeonTierPlanner.GetQuizSlotId(tier, roomInTier);
                    bool afterIntro = roomInTier == DungeonTierPlanner.IntroRooms - 1;
                    QuizData intermissionQuiz = IntermissionQuizFactory.BuildActQuiz(plan, tier, afterIntro, encounterRandom);
                    if (intermissionQuiz != null)
                    {
                        intermissionQuiz.quizId = quizSlotId;
                        QuizManager.Instance?.RegisterRuntimeQuiz(intermissionQuiz);
                    }

                    RoomLayout quizLayout = RoomLayoutGenerator.GenerateThemed(
                        encounterRandom, globalRoomIndex + 500, RoomLayoutGenerator.GetActBiome(tier), RoomEncounterPhase.Mix, false);
                    quizLayout.halfWidth = Mathf.Min(quizLayout.halfWidth, 22f);
                    quizLayout.halfDepth = Mathf.Min(quizLayout.halfDepth, 20f);

                    Vector3 quizCenter = runOrigin + new Vector3(0f, 0f, nextRoomStartZ + quizLayout.halfDepth);
                    RuntimeRoomBuilder.BuiltRoom quizRoom = RuntimeRoomBuilder.CreateQuizRoom(
                        transform,
                        $"T{tier + 1}_Quiz_{quizSlotId}",
                        quizCenter,
                        quizLayout,
                        true,
                        true,
                        quizSlotId,
                        floorMaterial,
                        wallMaterial);

                    builtRooms.Add(quizRoom);
                    nextRoomStartZ = quizCenter.z + quizLayout.halfDepth + RuntimeRoomBuilder.CorridorLength;
                    yield return null;
                }
            }
        }

        WireRoomConnections();
        PlacePlayerInFirstRoom();
        GameCameraSetup.EnsureFollowCamera();
        firstRoomTriggerActivated = false;

        RunManager.Instance?.ConfigureTierRun(totalTiers);

        IsGenerating = false;
        generateRoutine = null;
    }

    private RoomEncounterConfig BuildTierEncounter(DungeonTierPlan plan, int roomInTier, int tierIndex)
    {
        RoomEncounterPhase phase = DungeonTierPlanner.GetPhase(roomInTier);

        switch (phase)
        {
            case RoomEncounterPhase.Intro:
            {
                int slot = DungeonTierPlanner.GetIntroSlot(roomInTier);
                GameObject prefab = enemyPrefabs[plan.enemyIndices[slot]];
                return new RoomEncounterConfig
                {
                    enemyPrefabs = new[] { prefab },
                    minEnemies = 1,
                    maxEnemies = 3,
                    difficultyWeight = 1f,
                    phase = phase,
                    tierIndex = tierIndex,
                    roomInTier = roomInTier,
                    introCodexId = plan.codexIds[slot]
                };
            }
            case RoomEncounterPhase.Mix:
            {
                GameObject[] mix = BuildMixPrefabs(plan, roomInTier, tierIndex, enemyPrefabs);
                int mixSlot = roomInTier - DungeonTierPlanner.IntroRooms;
                int min = 2 + mixSlot;
                int max = Mathf.Min(5, min + 2 + tierIndex);
                return new RoomEncounterConfig
                {
                    enemyPrefabs = mix,
                    minEnemies = min,
                    maxEnemies = max,
                    difficultyWeight = 1f + mixSlot * 0.15f + tierIndex * 0.2f,
                    phase = phase,
                    tierIndex = tierIndex,
                    roomInTier = roomInTier
                };
            }
            default:
            {
                GameObject bossPrefab = EnemyPrefabFactory.GetBossPrefab(tierIndex);
                return new RoomEncounterConfig
                {
                    enemyPrefabs = new[] { bossPrefab },
                    minEnemies = 1,
                    maxEnemies = 1,
                    difficultyWeight = 1.5f + tierIndex * 0.35f,
                    phase = RoomEncounterPhase.Boss,
                    tierIndex = tierIndex,
                    roomInTier = roomInTier,
                    isBossRoom = true,
                    spawnBossElite = false
                };
            }
        }
    }

    private static GameObject[] BuildMixPrefabs(DungeonTierPlan plan, int roomInTier, int tierIndex, GameObject[] enemyPrefabs)
    {
        int mixSlot = roomInTier - DungeonTierPlanner.IntroRooms;
        GameObject[] all = new GameObject[plan.enemyIndices.Length];
        for (int i = 0; i < plan.enemyIndices.Length; i++)
            all[i] = enemyPrefabs[plan.enemyIndices[i]];

        // Preferred pairings per act from cursor_prompt.
        switch (tierIndex)
        {
            case 0 when mixSlot == 0:
                return new[] { all[0], all[3] };
            case 0 when mixSlot == 1:
                return new[] { all[1], all[2] };
            case 1 when mixSlot == 0:
                return new[] { all[3], all[0] };
            case 1 when mixSlot == 1:
                return new[] { all[1], all[2] };
            case 2 when mixSlot == 0:
                return new[] { all[0], all[3] };
            case 2 when mixSlot == 1:
                return new[] { all[1], all[2] };
            default:
                return all;
        }
    }

    private static GameObject[] TryLoadDefaultEnemyPrefabs()
    {
        string[] names =
        {
            "NullPointerEnemy",
            "StackOverflowEnemy",
            "OutOfMemoryEnemy",
            "ConcurrentModificationEnemy"
        };

        var found = new List<GameObject>();
        foreach (string name in names)
        {
            GameObject prefab = Resources.Load<GameObject>(name);
            if (prefab != null)
                found.Add(prefab);
        }

        return found.Count > 0 ? found.ToArray() : null;
    }

    public void ActivateFirstRoomTrigger()
    {
        if (firstRoomTriggerActivated || builtRooms.Count == 0)
            return;

        AddFirstRoomStartTrigger(builtRooms[0]);
        firstRoomTriggerActivated = true;
    }

    public void TryStartFirstRoomIfNeeded()
    {
        if (builtRooms.Count == 0 || builtRooms[0].room == null)
            return;

        builtRooms[0].room.StartRoom();
    }

    public void StartFirstCombatRoom() => ActivateFirstRoomTrigger();

    private void WireRoomConnections()
    {
        for (int i = 0; i < builtRooms.Count - 1; i++)
        {
            RuntimeRoomBuilder.BuiltRoom current = builtRooms[i];
            RuntimeRoomBuilder.BuiltRoom next = builtRooms[i + 1];
            if (current.exitTeleporter == null) continue;

            DoorTransition door = current.exitTeleporter.GetComponent<DoorTransition>();
            door.Configure(current.room, next.room, next.entrySpawnPoint);
        }
    }

    private void PlacePlayerInFirstRoom()
    {
        if (builtRooms.Count == 0) return;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogWarning("ProceduralDungeonGenerator: No player found to reposition.");
            return;
        }

        Vector3 spawnPosition = builtRooms[0].entrySpawnPoint.position + firstRoomPlayerOffset;
        player.position = spawnPosition;
        PlayerFloorSnap.Snap(player);
        player.GetComponent<PlayerGroundLock>()?.ForceSnapNow();

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = Vector3.zero;

        GameCameraSetup.SnapCameraToPlayer(player);
    }

    private void AddFirstRoomStartTrigger(RuntimeRoomBuilder.BuiltRoom firstRoom)
    {
        GameObject triggerObject = new GameObject("FirstRoomTrigger");
        triggerObject.transform.SetParent(firstRoom.root, false);
        triggerObject.transform.localPosition = new Vector3(0f, 2f, 0f);

        float triggerSize = Mathf.Min(firstRoom.layout.halfWidth, firstRoom.layout.halfDepth) * 1.2f;
        BoxCollider trigger = triggerObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(triggerSize, 4f, triggerSize);

        RoomTrigger roomTrigger = triggerObject.AddComponent<RoomTrigger>();
        roomTrigger.AssignRoom(firstRoom.room);
    }

    private Vector3 GetDungeonOrigin()
    {
        if (avoidTransform != null)
        {
            Vector3 scale = avoidTransform.lossyScale;
            float halfExtent = 5f * Mathf.Max(scale.x, scale.z);
            Vector3 pos = avoidTransform.position;
            return new Vector3(pos.x, 0f, pos.z + halfExtent + avoidMargin);
        }

        GameObject plane = GameObject.Find("Plane");
        if (plane != null)
        {
            Vector3 scale = plane.transform.lossyScale;
            float halfExtent = 5f * Mathf.Max(scale.x, scale.z);
            Vector3 pos = plane.transform.position;
            return new Vector3(pos.x, 0f, pos.z + halfExtent + avoidMargin);
        }

        return dungeonWorldOffset;
    }

    private void RemoveLegacyHandPlacedRooms()
    {
        DisableAndDestroy(GameObject.Find("Room_1"));
        DisableAndDestroy(GameObject.Find("Room_2"));

        Room[] existingRooms = FindObjectsByType<Room>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Room room in existingRooms)
        {
            if (room == null || room.transform.IsChildOf(transform))
                continue;
            DisableAndDestroy(room.gameObject);
        }

        DoorTransition[] legacyDoors = FindObjectsByType<DoorTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (DoorTransition door in legacyDoors)
        {
            if (door == null || door.transform.IsChildOf(transform))
                continue;
            DisableAndDestroy(door.gameObject);
        }
    }

    private static void DisableAndDestroy(GameObject target)
    {
        if (target == null) return;
        target.SetActive(false);
        Object.Destroy(target);
    }

    public void ClearRun()
    {
        ClearGeneratedRooms();
        firstRoomTriggerActivated = false;
    }

    public void DevSkipToRoom(int tierIndex, int roomInTier)
    {
        if (devSkipRoutine != null)
            StopCoroutine(devSkipRoutine);
        devSkipRoutine = StartCoroutine(DevSkipToRoomRoutine(tierIndex, roomInTier));
    }

    private Coroutine devSkipRoutine;

    private IEnumerator DevSkipToRoomRoutine(int tierIndex, int roomInTier)
    {
        PauseMenuUI.Instance?.Hide();
        DevSkipMenu.Instance?.Hide();
        GameplayStateManager.ForceClearWorldPause();

        HubManager hub = HubManager.Instance;
        if (hub != null && hub.IsPlayerInHub)
        {
            hub.BeginDungeonRun();
            while (IsGenerating || hub.IsEnteringDungeon)
                yield return null;
        }

        if (builtRooms.Count == 0)
        {
            GenerateRun();
            while (IsGenerating)
                yield return null;
        }

        RuntimeRoomBuilder.BuiltRoom target = FindBuiltCombatRoom(tierIndex, roomInTier);
        if (target.room == null)
        {
            Debug.LogWarning($"DevSkip: no room for act {tierIndex + 1}, slot {roomInTier + 1}.");
            yield break;
        }

        foreach (RuntimeRoomBuilder.BuiltRoom built in builtRooms)
        {
            if (built.isQuizRoom || built.room == null)
                continue;

            if (built.room == target.room)
            {
                built.room.DevResetForSkip();
                built.room.StartRoom();
            }
            else if (!built.room.IsRoomCleared)
            {
                built.room.MarkClearedForTransition();
            }
        }

        GameObject playerObj = player != null ? player.gameObject : GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null && target.entrySpawnPoint != null)
        {
            playerObj.transform.position = target.entrySpawnPoint.position + firstRoomPlayerOffset;
            PlayerFloorSnap.Snap(playerObj.transform);
            playerObj.GetComponent<PlayerGroundLock>()?.ForceSnapNow();
            Rigidbody rb = playerObj.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;
            playerObj.GetComponent<Health>()?.ResetToFull();
            playerObj.GetComponent<PlayerProceduralAnim>()?.ResetPoseImmediate();
            GameCameraSetup.SnapCameraToPlayer(playerObj.transform);
        }

        GameplayStateManager.Instance?.SetInHub(false);
        if (GameplayStateManager.Instance != null && !GameplayStateManager.Instance.HasRunBegun)
            GameplayStateManager.Instance.EndRunIntro();

        RunManager.Instance?.BeginDungeonRun();
        RunManager.Instance?.DevSetTier(tierIndex);

        PauseMenuUI.Instance?.Hide();
        CombatTextManager.Show(
            target.entrySpawnPoint != null ? target.entrySpawnPoint.position : Vector3.zero,
            $"Dev skip: Act {tierIndex + 1} room {roomInTier + 1}",
            new Color(0.5f, 1f, 0.65f),
            CombatTextType.Heal);

        devSkipRoutine = null;
    }

    private RuntimeRoomBuilder.BuiltRoom FindBuiltCombatRoom(int tierIndex, int roomInTier)
    {
        foreach (RuntimeRoomBuilder.BuiltRoom built in builtRooms)
        {
            if (built.isQuizRoom || built.room == null)
                continue;
            if (built.room.TierIndex == tierIndex && built.room.RoomInTier == roomInTier)
                return built;
        }

        return default;
    }

    private void ClearGeneratedRooms()
    {
        IsClearing = true;

        for (int i = 0; i < builtRooms.Count; i++)
            builtRooms[i].room?.PrepareForDestroy();

        builtRooms.Clear();

        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        IsClearing = false;
    }
}
