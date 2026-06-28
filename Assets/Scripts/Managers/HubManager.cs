using UnityEngine;
using System.Collections;

public class HubManager : MonoBehaviour
{
    public static HubManager Instance { get; private set; }

    public static readonly Vector3 HubWorldOrigin = new Vector3(0f, 0f, -90f);

    private Transform hubRoot;
    private Transform playerSpawn;
    private Transform dungeonGate;
    private bool hubBuilt;
    private bool isEnteringDungeon;

    public bool IsPlayerInHub { get; private set; } = true;
    public bool IsEnteringDungeon => isEnteringDungeon;
    public Transform PlayerSpawn => playerSpawn;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        MetaProgressSave.LoadOrCreate();
    }

    void Start()
    {
        BuildHubIfNeeded();
    }

    public void BuildHubIfNeeded()
    {
        if (hubBuilt) return;
        hubBuilt = true;

        hubRoot = new GameObject("SyntaxRealm_Hub").transform;
        hubRoot.position = HubWorldOrigin;

        Material floorMat = MaterialFactory.CreateFloorMaterial(new Color(0.18f, 0.22f, 0.32f));
        Material wallMat = MaterialFactory.CreateWallMaterial(new Color(0.25f, 0.3f, 0.42f));

        CreateFloor(hubRoot, floorMat);
        CreateWalls(hubRoot, wallMat);
        CreateHubLights(hubRoot);
        CreateHubDecor(hubRoot);
        CreateUpgradeRoom(hubRoot, wallMat, floorMat);
        CreateCodeTerminalRoom(hubRoot, wallMat, floorMat);

        playerSpawn = CreateMarker(hubRoot, "HubSpawn", new Vector3(0f, 0f, -10f));
        dungeonGate = CreateMarker(hubRoot, "DungeonGate", new Vector3(0f, 0f, 14f));

        CreateGateTrigger(hubRoot, dungeonGate.localPosition);
        CreateGateVisual(hubRoot, dungeonGate.localPosition);
        SpawnHubNpcs(hubRoot);
    }

    public void EnterHub(Transform player, bool fromDeath = false)
    {
        BuildHubIfNeeded();
        RunStateCleanup.ClearTransientRunState();
        JavaMinigameManager.Instance?.ForceResetSession();
        QuizManager.Instance?.AbortSession();
        IsPlayerInHub = true;
        GameplayStateManager.Instance?.SetInHub(true);
        GameplayStateManager.Instance?.SetGameOver(false);

        ProceduralDungeonGenerator generator = FindAnyObjectByType<ProceduralDungeonGenerator>();
        generator?.ClearRun();

        if (player != null && playerSpawn != null)
        {
            player.position = hubRoot.TransformPoint(playerSpawn.localPosition);
            PlayerFloorSnap.Snap(player);
            player.GetComponent<PlayerGroundLock>()?.ForceSnapNow();
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;
            player.GetComponent<PlayerWallet>()?.ResetWallet();
            player.GetComponent<PlayerHudUI>()?.SnapToCurrentHealth();
            // Clear any death-pose lock so the character stands upright in the hub.
            player.GetComponent<PlayerProceduralAnim>()?.ResetFromDeath();
        }

        GameCameraSetup.SnapCameraToPlayer(player);

        if (!fromDeath)
            DialogueRunner.Instance?.PlaySequence("hub_welcome");

        AudioManager.Instance?.PlayMusic(MusicTrack.Hub);
    }

    public void BeginDungeonRun()
    {
        if (!IsPlayerInHub || isEnteringDungeon) return;
        StartCoroutine(BeginDungeonRunRoutine());
    }

    private IEnumerator BeginDungeonRunRoutine()
    {
        isEnteringDungeon = true;
        JavaMinigameManager.Instance?.ForceResetSession();
        QuizManager.Instance?.AbortSession();

        MetaProgressSave.RecordRunStarted();
        IsPlayerInHub = false;
        GameplayStateManager.Instance?.SetInHub(false);

        ProceduralDungeonGenerator generator = FindAnyObjectByType<ProceduralDungeonGenerator>();
        if (generator == null)
        {
            Debug.LogError("BeginDungeonRun: ProceduralDungeonGenerator not found in scene.");
            FailDungeonEntry();
            yield break;
        }

        yield return generator.GenerateRunAndWait();

        var rooms = generator.BuiltRooms;
        if (rooms == null || rooms.Count == 0)
        {
            Debug.LogError("BeginDungeonRun: dungeon generation produced no rooms.");
            FailDungeonEntry();
            yield break;
        }

        generator.ActivateFirstRoomTrigger();

        RunManager.Instance?.BeginDungeonRun();
        AudioManager.Instance?.PlayMusic(MusicTrack.Dungeon);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            isEnteringDungeon = false;
            yield break;
        }

        if (rooms[0].entrySpawnPoint == null)
        {
            Debug.LogError("BeginDungeonRun: first room is missing an entry spawn point.");
            FailDungeonEntry();
            yield break;
        }

        Vector3 spawn = rooms[0].entrySpawnPoint.position + new Vector3(0f, 0f, -2f);
        player.transform.position = spawn;
        PlayerFloorSnap.Snap(player.transform);
        player.GetComponent<PlayerGroundLock>()?.ForceSnapNow();

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;

        GameCameraSetup.SnapCameraToPlayer(player.transform);

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        inventory?.ClearForNewRun();

        PlayerWallet wallet = player.GetComponent<PlayerWallet>();
        wallet?.ResetWallet();

        Health health = player.GetComponent<Health>();
        health?.ResetToFull();

        WeaponController weapons = player.GetComponent<WeaponController>();
        weapons?.RefreshEquippedVisual();

        GameplayStateManager.Instance?.BeginRunIntro();
        DialogueTriggerManager triggers = FindAnyObjectByType<DialogueTriggerManager>();
        triggers?.StartOpeningSequence();

        isEnteringDungeon = false;
    }

    private void FailDungeonEntry()
    {
        IsPlayerInHub = true;
        isEnteringDungeon = false;
        GameplayStateManager.Instance?.SetInHub(true);
    }

    private void SpawnHubNpcs(Transform root)
    {
        SpawnNpc(root, "Gosling_NPC", new Vector3(-10f, 0f, -2f),
            NPCVisualBuilder.NpcStyle.Gosling, "gosling", "James Gosling", new Color(0.6f, 0.85f, 1f));
        SpawnNpc(root, "Bloch_NPC", new Vector3(10f, 0f, -2f),
            NPCVisualBuilder.NpcStyle.Bloch, "bloch", "Joshua Bloch", new Color(1f, 0.75f, 0.4f));
        SpawnNpc(root, "Liskov_NPC", new Vector3(0f, 0f, -6f),
            NPCVisualBuilder.NpcStyle.Liskov, "liskov", "Barbara Liskov", new Color(0.85f, 0.65f, 1f),
            typeof(HubPracticeNpc));
    }

    private static void SpawnNpc(Transform root, string name, Vector3 localPos,
        NPCVisualBuilder.NpcStyle style, string npcId, string displayName, Color promptColor,
        System.Type extraComponent = null)
    {
        GameObject existing = GameObject.Find(name);
        if (existing != null) Object.Destroy(existing);

        GameObject npc = new GameObject(name);
        npc.transform.SetParent(root, false);
        npc.transform.localPosition = localPos;
        NPCVisualBuilder.Apply(npc, style);

        NPCInteractable interact = npc.AddComponent<NPCInteractable>();
        interact.Configure(npcId, displayName, promptColor);

        if (extraComponent != null)
            npc.AddComponent(extraComponent);
    }

    private static void CreateGateVisual(Transform root, Vector3 localPos)
    {
        GameObject arch = GameObject.CreatePrimitive(PrimitiveType.Cube);
        arch.name = "DungeonGateVisual";
        arch.transform.SetParent(root, false);
        arch.transform.localPosition = localPos + new Vector3(0f, 2f, 0f);
        arch.transform.localScale = new Vector3(5f, 4f, 0.6f);
        arch.GetComponent<Renderer>().sharedMaterial =
            MaterialFactory.CreateWallMaterial(new Color(0.25f, 0.85f, 0.45f));
        Object.Destroy(arch.GetComponent<Collider>());
    }

    private void CreateGateTrigger(Transform root, Vector3 localPos)
    {
        GameObject gate = new GameObject("DungeonGateTrigger");
        gate.transform.SetParent(root, false);
        gate.transform.localPosition = localPos;

        BoxCollider col = gate.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(6f, 4f, 3f);

        gate.AddComponent<HubDungeonGate>();
    }

    private static Transform CreateMarker(Transform parent, string name, Vector3 localPos)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        return obj.transform;
    }

    private static void CreateFloor(Transform parent, Material mat)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "HubFloor";
        floor.transform.SetParent(parent, false);
        floor.transform.localPosition = new Vector3(0f, -0.5f, 0f);
        floor.transform.localScale = new Vector3(42f, 1f, 36f);
        floor.GetComponent<Renderer>().sharedMaterial = mat;
        GroundUtility.MarkAsGround(floor);
    }

    private static void CreateWalls(Transform parent, Material mat)
    {
        CreateWall(parent, "Wall_N", new Vector3(0f, 2f, 18f), new Vector3(42f, 4f, 1f), mat);
        CreateWall(parent, "Wall_S", new Vector3(0f, 2f, -18f), new Vector3(42f, 4f, 1f), mat);
        CreateWall(parent, "Wall_E", new Vector3(21f, 2f, 0f), new Vector3(1f, 4f, 36f), mat);
        CreateWall(parent, "Wall_W", new Vector3(-21f, 2f, 0f), new Vector3(1f, 4f, 36f), mat);
    }

    private static void CreateHubDecor(Transform parent)
    {
        Material accent = MaterialFactory.CreateFloorMaterial(new Color(0.22f, 0.55f, 0.42f));
        Material sign = MaterialFactory.CreateWallMaterial(new Color(0.35f, 0.4f, 0.55f));

        GameObject plaza = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plaza.name = "HubPlaza";
        plaza.transform.SetParent(parent, false);
        plaza.transform.localPosition = new Vector3(0f, 0.02f, 2f);
        plaza.transform.localScale = new Vector3(10f, 0.08f, 8f);
        plaza.GetComponent<Renderer>().sharedMaterial = accent;
        Object.Destroy(plaza.GetComponent<Collider>());

        Vector3[] pillars =
        {
            new Vector3(-14f, 2f, 8f), new Vector3(14f, 2f, 8f),
            new Vector3(-14f, 2f, -8f), new Vector3(14f, 2f, -8f)
        };
        foreach (Vector3 pos in pillars)
        {
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.transform.SetParent(parent, false);
            pillar.transform.localPosition = pos;
            pillar.transform.localScale = new Vector3(1.2f, 2f, 1.2f);
            pillar.GetComponent<Renderer>().sharedMaterial = sign;
            Object.Destroy(pillar.GetComponent<Collider>());
        }
    }

    private static void CreateUpgradeRoom(Transform parent, Material wallMat, Material floorMat)
    {
        Vector3 roomOffset = new Vector3(-16f, 0f, 6f);
        GameObject room = new GameObject("UpgradeRoom");
        room.transform.SetParent(parent, false);
        room.transform.localPosition = roomOffset;

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.SetParent(room.transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.45f, 0f);
        floor.transform.localScale = new Vector3(8f, 1f, 7f);
        floor.GetComponent<Renderer>().sharedMaterial = MaterialFactory.CreateFloorMaterial(new Color(0.25f, 0.18f, 0.12f));

        CreateWall(room.transform, "ForgeWall_N", new Vector3(0f, 2f, 3.5f), new Vector3(8f, 4f, 1f), wallMat);
        CreateWall(room.transform, "ForgeWall_S", new Vector3(0f, 2f, -3.5f), new Vector3(8f, 4f, 1f), wallMat);
        CreateWall(room.transform, "ForgeWall_W", new Vector3(-4f, 2f, 0f), new Vector3(1f, 4f, 7f), wallMat);

        GameObject anvil = GameObject.CreatePrimitive(PrimitiveType.Cube);
        anvil.transform.SetParent(room.transform, false);
        anvil.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        anvil.transform.localScale = new Vector3(1.6f, 0.5f, 1.2f);
        anvil.GetComponent<Renderer>().sharedMaterial = MaterialFactory.CreateWallMaterial(new Color(0.45f, 0.35f, 0.3f));
        Object.Destroy(anvil.GetComponent<Collider>());

        GameObject forgeNpc = new GameObject("ForgeTerminal");
        forgeNpc.transform.SetParent(room.transform, false);
        forgeNpc.transform.localPosition = new Vector3(0f, 0f, 1.5f);
        BoxCollider col = forgeNpc.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(4f, 3f, 3f);
        forgeNpc.AddComponent<HubForgeInteractable>();
    }

    private static void CreateCodeTerminalRoom(Transform parent, Material wallMat, Material floorMat)
    {
        Vector3 roomOffset = new Vector3(16f, 0f, -6f);
        GameObject room = new GameObject("CodeTerminalRoom");
        room.transform.SetParent(parent, false);
        room.transform.localPosition = roomOffset;

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.SetParent(room.transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.45f, 0f);
        floor.transform.localScale = new Vector3(8f, 1f, 7f);
        floor.GetComponent<Renderer>().sharedMaterial =
            MaterialFactory.CreateFloorMaterial(new Color(0.08f, 0.14f, 0.18f));

        CreateWall(room.transform, "TerminalWall_N", new Vector3(0f, 2f, 3.5f), new Vector3(8f, 4f, 1f), wallMat);
        CreateWall(room.transform, "TerminalWall_S", new Vector3(0f, 2f, -3.5f), new Vector3(8f, 4f, 1f), wallMat);
        CreateWall(room.transform, "TerminalWall_E", new Vector3(4f, 2f, 0f), new Vector3(1f, 4f, 7f), wallMat);

        GameObject console = GameObject.CreatePrimitive(PrimitiveType.Cube);
        console.name = "TerminalConsole";
        console.transform.SetParent(room.transform, false);
        console.transform.localPosition = new Vector3(0f, 1.1f, 0f);
        console.transform.localScale = new Vector3(2.2f, 1.6f, 0.4f);
        console.GetComponent<Renderer>().sharedMaterial =
            MaterialFactory.CreateWallMaterial(new Color(0.12f, 0.22f, 0.28f));
        Object.Destroy(console.GetComponent<Collider>());

        GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
        screen.transform.SetParent(console.transform, false);
        screen.transform.localPosition = new Vector3(0f, 0.15f, -0.52f);
        screen.transform.localScale = new Vector3(0.85f, 0.55f, 0.1f);
        screen.GetComponent<Renderer>().sharedMaterial =
            MaterialFactory.CreateWallMaterial(new Color(0.25f, 0.85f, 0.95f));
        Object.Destroy(screen.GetComponent<Collider>());

        GameObject terminal = new GameObject("CodeTerminal");
        terminal.transform.SetParent(room.transform, false);
        terminal.transform.localPosition = new Vector3(0f, 0f, 1.8f);
        BoxCollider col = terminal.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(5f, 3f, 3f);
        terminal.AddComponent<HubCodeTerminalInteractable>();

        GameObject lightObj = new GameObject("TerminalLight");
        lightObj.transform.SetParent(room.transform, false);
        lightObj.transform.localPosition = new Vector3(0f, 3.5f, 0f);
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(0.45f, 0.95f, 1f);
        light.intensity = 2.4f;
        light.range = 12f;
    }

    private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.tag = "Wall";
        wall.transform.SetParent(parent, false);
        wall.transform.localPosition = pos;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = mat;
        if (wall.GetComponent<OcclusionFadeTarget>() == null)
            wall.AddComponent<OcclusionFadeTarget>();
    }

    private static void CreateHubLights(Transform parent)
    {
        Vector3[] positions =
        {
            new Vector3(-10f, 5f, -6f),
            new Vector3(10f, 5f, -6f),
            new Vector3(0f, 5f, 10f),
            new Vector3(-16f, 5f, 6f),
            new Vector3(0f, 6f, 0f)
        };

        foreach (Vector3 pos in positions)
        {
            GameObject lightObj = new GameObject("HubLight");
            lightObj.transform.SetParent(parent, false);
            lightObj.transform.localPosition = pos;
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.intensity = 2f;
            light.range = 24f;
            light.color = new Color(0.95f, 0.9f, 1f);
        }
    }
}
