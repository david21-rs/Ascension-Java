// Assembles floor meshes, walls, doors, and spawn points for a room.
using UnityEngine;

public static class RuntimeRoomBuilder
{
    public const float DoorWidth = 5f;
    public const float WallHeight = 2.25f;
    public const float WallScaleY = 4.5f;
    public const float WallThickness = 1.2f;
    public const float CorridorLength = 14f;

    public struct BuiltRoom
    {
        public Room room;
        public QuizRoom quizRoom;
        public Transform root;
        public Transform entrySpawnPoint;
        public Transform exitTeleporter;
        public GameObject northDoorBlocker;
        public RoomLayout layout;
        public float northEdgeZ;
        public bool isQuizRoom;
    }

    public static BuiltRoom CreateCombatRoom(
        Transform parent,
        string roomName,
        Vector3 worldPosition,
        RoomLayout layout,
        bool hasSouthEntry,
        bool hasNorthExit,
        Material floorMaterial,
        Material wallMaterial)
    {
        GameObject rootObject = new GameObject(roomName);
        rootObject.transform.SetParent(parent, false);
        rootObject.transform.position = worldPosition;

        Material roomFloorMaterial = floorMaterial != null
            ? CreateTintedMaterial(floorMaterial, layout.floorTint)
            : MaterialFactory.CreateFloorMaterial(layout.floorTint);
        Material roomWallMaterial = wallMaterial != null
            ? CreateTintedMaterial(wallMaterial, layout.floorTint * 1.2f)
            : MaterialFactory.CreateWallMaterial(layout.floorTint * 1.35f);
        Material pillarMaterial = MaterialFactory.CreateWallMaterial(layout.pillarTint);
        Material accentMaterial = MaterialFactory.CreateWallMaterial(layout.accentTint);

        CreateFloor(rootObject.transform, layout, roomFloorMaterial, hasNorthExit);
        CreateWalls(rootObject.transform, layout, hasSouthEntry, hasNorthExit, roomWallMaterial);
        CreateArenaSkirt(rootObject.transform, layout, hasNorthExit, roomWallMaterial);
        CreateDistantBackdrop(rootObject.transform, layout, hasNorthExit);
        CreatePillars(rootObject.transform, layout, pillarMaterial);
        CreateObstacles(rootObject.transform, layout, accentMaterial);
        CreateShapeAccent(rootObject.transform, layout, accentMaterial);
        CreateBiomeDecor(rootObject.transform, layout, accentMaterial);
        CreateRoomLights(rootObject.transform, layout);

        float entryZ = hasSouthEntry ? -layout.halfDepth + 5f : -3f;
        Transform entrySpawn = CreateChild(rootObject.transform, "EntrySpawnPoint", new Vector3(0f, 0f, entryZ));

        GameObject northBlocker = null;
        Transform exitTeleporter = null;
        float northEdgeZ = worldPosition.z + layout.halfDepth;

        Room room = rootObject.AddComponent<Room>();

        if (hasNorthExit)
        {
            Vector3 blockerLocal = new Vector3(0f, 2.75f, layout.halfDepth - 0.55f);
            northBlocker = CreateDoorBlocker(rootObject.transform, "North_Door_Blocker", blockerLocal, roomWallMaterial);
            northBlocker.SetActive(true);
            BuildCorridor(rootObject.transform, layout, roomWallMaterial);
            GameObject corridorBlocker = CreateDoorBlocker(
                rootObject.transform,
                "Corridor_Blocker",
                new Vector3(0f, 2.75f, layout.halfDepth + CorridorLength * 0.35f),
                roomWallMaterial);
            corridorBlocker.SetActive(true);
            exitTeleporter = CreateExitTeleporter(
                rootObject.transform,
                new Vector3(0f, 2f, layout.halfDepth + CorridorLength * 0.5f),
                new Vector3(DoorWidth + 3f, 8f, CorridorLength + 4f));
            room.ConfigureDoors(new[] { northBlocker, corridorBlocker });
        }
        else
        {
            room.ConfigureDoors(System.Array.Empty<GameObject>());
        }

        room.ConfigureLayout(layout);

        CreateEntryTrigger(rootObject.transform, room, layout, hasSouthEntry);

        return new BuiltRoom
        {
            room = room,
            quizRoom = null,
            root = rootObject.transform,
            entrySpawnPoint = entrySpawn,
            exitTeleporter = exitTeleporter,
            northDoorBlocker = northBlocker,
            layout = layout,
            northEdgeZ = northEdgeZ + CorridorLength,
            isQuizRoom = false
        };
    }

    public static BuiltRoom CreateQuizRoom(
        Transform parent,
        string roomName,
        Vector3 worldPosition,
        RoomLayout layout,
        bool hasSouthEntry,
        bool hasNorthExit,
        string quizId,
        Material floorMaterial,
        Material wallMaterial)
    {
        GameObject rootObject = new GameObject(roomName);
        rootObject.transform.SetParent(parent, false);
        rootObject.transform.position = worldPosition;

        Material roomFloorMaterial = floorMaterial != null
            ? CreateTintedMaterial(floorMaterial, layout.floorTint * 1.15f)
            : MaterialFactory.CreateFloorMaterial(layout.floorTint * 1.15f);
        Material roomWallMaterial = wallMaterial != null
            ? CreateTintedMaterial(wallMaterial, layout.floorTint * 1.3f)
            : MaterialFactory.CreateWallMaterial(layout.floorTint * 1.3f);

        CreateFloor(rootObject.transform, layout, roomFloorMaterial, hasNorthExit);
        CreateWalls(rootObject.transform, layout, hasSouthEntry, hasNorthExit, roomWallMaterial);
        CreateArenaSkirt(rootObject.transform, layout, hasNorthExit, roomWallMaterial);
        CreateDistantBackdrop(rootObject.transform, layout, hasNorthExit);
        CreateRoomLights(rootObject.transform, layout);

        float entryZ = hasSouthEntry ? -layout.halfDepth + 5f : -3f;
        Transform entrySpawn = CreateChild(rootObject.transform, "EntrySpawnPoint", new Vector3(0f, 0f, entryZ));

        GameObject northBlocker = null;
        Transform exitTeleporter = null;
        float northEdgeZ = worldPosition.z + layout.halfDepth;

        Room room = rootObject.AddComponent<Room>();

        if (hasNorthExit)
        {
            Vector3 blockerLocal = new Vector3(0f, 2.75f, layout.halfDepth - 0.55f);
            northBlocker = CreateDoorBlocker(rootObject.transform, "North_Door_Blocker", blockerLocal, roomWallMaterial);
            northBlocker.SetActive(true);
            BuildCorridor(rootObject.transform, layout, roomWallMaterial);
            GameObject corridorBlocker = CreateDoorBlocker(
                rootObject.transform,
                "Corridor_Blocker",
                new Vector3(0f, 2.75f, layout.halfDepth + CorridorLength * 0.35f),
                roomWallMaterial);
            corridorBlocker.SetActive(true);
            exitTeleporter = CreateExitTeleporter(
                rootObject.transform,
                new Vector3(0f, 2f, layout.halfDepth + CorridorLength * 0.5f),
                new Vector3(DoorWidth + 3f, 8f, CorridorLength + 4f));
            room.ConfigureDoors(new[] { northBlocker, corridorBlocker });
        }
        else
        {
            room.ConfigureDoors(System.Array.Empty<GameObject>());
        }

        room.ConfigureLayout(layout);
        room.ConfigureAsQuizRoom();

        QuizRoom quizRoom = rootObject.AddComponent<QuizRoom>();
        quizRoom.Configure(quizId, room, northBlocker);

        SpawnQuizNpc(rootObject.transform, quizRoom, layout);

        return new BuiltRoom
        {
            room = room,
            quizRoom = quizRoom,
            root = rootObject.transform,
            entrySpawnPoint = entrySpawn,
            exitTeleporter = exitTeleporter,
            northDoorBlocker = northBlocker,
            layout = layout,
            northEdgeZ = northEdgeZ + CorridorLength,
            isQuizRoom = true
        };
    }

    private static void SpawnQuizNpc(Transform roomRoot, QuizRoom quizRoom, RoomLayout layout)
    {
        GameObject npc = new GameObject("Liskov_NPC");
        npc.transform.SetParent(roomRoot, false);
        npc.transform.localPosition = new Vector3(0f, 0f, layout.halfDepth * 0.15f);
        NPCVisualBuilder.Apply(npc, NPCVisualBuilder.NpcStyle.Liskov);

        QuizNPCInteractable interact = npc.AddComponent<QuizNPCInteractable>();
        interact.Configure(quizRoom.QuizId, quizRoom);
    }

    private static void CreateFloor(Transform parent, RoomLayout layout, Material material, bool includeCorridor)
    {
        float floorDepth = layout.halfDepth * 2f;
        float floorCenterZ = 0f;

        if (includeCorridor)
        {
            floorDepth += CorridorLength;
            floorCenterZ = CorridorLength * 0.5f;
        }

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.SetParent(parent, false);
        floor.transform.localPosition = new Vector3(0f, -0.5f, floorCenterZ);
        floor.transform.localScale = new Vector3(layout.halfWidth * 2f, 1f, floorDepth);
        ApplyMaterial(floor, material);
        GroundUtility.MarkAsGround(floor);

        GameObject trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trim.name = "FloorTrim";
        trim.transform.SetParent(parent, false);
        trim.transform.localPosition = new Vector3(0f, 0.11f, floorCenterZ);
        trim.transform.localScale = new Vector3(layout.halfWidth * 2f - 1f, 0.08f, floorDepth - 1f);
        ApplyMaterial(trim, GetSharedTrimMaterial());
        Collider trimCollider = trim.GetComponent<Collider>();
        if (trimCollider != null)
            Object.Destroy(trimCollider);
    }

    private static void CreateArenaSkirt(Transform parent, RoomLayout layout, bool includeCorridor, Material wallMaterial)
    {
        float depth = layout.halfDepth * 2f;
        float centerZ = 0f;
        float halfW = layout.halfWidth;

        if (includeCorridor)
        {
            depth += CorridorLength;
            centerZ = CorridorLength * 0.5f;
        }

        float skirtHeight = 10f;
        float skirtThickness = 0.8f;
        float inset = 0.6f;
        Material skirtMat = GetTintedWallMaterial(layout.floorTint * 1.5f);

        CreateWall(parent, "Skirt_South", new Vector3(0f, skirtHeight * 0.5f, centerZ - depth * 0.5f + inset),
            new Vector3(halfW * 2f, skirtHeight, skirtThickness), skirtMat);
        CreateWall(parent, "Skirt_North", new Vector3(0f, skirtHeight * 0.5f, centerZ + depth * 0.5f - inset),
            new Vector3(halfW * 2f, skirtHeight, skirtThickness), skirtMat);
        CreateWall(parent, "Skirt_East", new Vector3(halfW - inset, skirtHeight * 0.5f, centerZ),
            new Vector3(skirtThickness, skirtHeight, depth), skirtMat);
        CreateWall(parent, "Skirt_West", new Vector3(-halfW + inset, skirtHeight * 0.5f, centerZ),
            new Vector3(skirtThickness, skirtHeight, depth), skirtMat);

        DisableSkirtColliders(parent, "Skirt_");
    }

    private static void DisableSkirtColliders(Transform parent, string prefix)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (!child.name.StartsWith(prefix)) continue;
            Collider col = child.GetComponent<Collider>();
            if (col != null)
                Object.Destroy(col);
        }
    }

    private static void CreateDistantBackdrop(Transform parent, RoomLayout layout, bool includeCorridor)
    {
        float depth = layout.halfDepth * 2f;
        float centerZ = 0f;
        float halfW = layout.halfWidth;

        if (includeCorridor)
        {
            depth += CorridorLength;
            centerZ = CorridorLength * 0.5f;
        }

        float backdropDist = 3f;
        float backdropHeight = 14f;
        Material backdropMat = GetSharedBackdropMaterial();

        CreateWall(parent, "Backdrop_South", new Vector3(0f, backdropHeight * 0.5f, centerZ - depth * 0.5f - backdropDist),
            new Vector3(halfW * 2f + backdropDist * 2f, backdropHeight, 0.4f), backdropMat);
        CreateWall(parent, "Backdrop_North", new Vector3(0f, backdropHeight * 0.5f, centerZ + depth * 0.5f + backdropDist),
            new Vector3(halfW * 2f + backdropDist * 2f, backdropHeight, 0.4f), backdropMat);
        CreateWall(parent, "Backdrop_East", new Vector3(halfW + backdropDist, backdropHeight * 0.5f, centerZ),
            new Vector3(0.4f, backdropHeight, depth + backdropDist * 2f), backdropMat);
        CreateWall(parent, "Backdrop_West", new Vector3(-halfW - backdropDist, backdropHeight * 0.5f, centerZ),
            new Vector3(0.4f, backdropHeight, depth + backdropDist * 2f), backdropMat);
    }

    private static void CreateRoomLights(Transform parent, RoomLayout layout)
    {
        float rangeMult = layout.isBossArena ? 1.6f : 1f;
        Vector3[] corners =
        {
            new Vector3(-layout.halfWidth * 0.65f, 4.5f, -layout.halfDepth * 0.65f),
            new Vector3(layout.halfWidth * 0.65f, 4.5f, -layout.halfDepth * 0.65f),
            new Vector3(-layout.halfWidth * 0.65f, 4.5f, layout.halfDepth * 0.65f),
            new Vector3(layout.halfWidth * 0.65f, 4.5f, layout.halfDepth * 0.65f)
        };

        for (int i = 0; i < corners.Length; i++)
        {
            GameObject lightObj = new GameObject($"RoomLight_{i + 1}");
            lightObj.transform.SetParent(parent, false);
            lightObj.transform.localPosition = corners[i];
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = i % 2 == 0 ? layout.primaryLightColor : layout.accentLightColor;
            light.intensity = layout.isBossArena ? 2.2f : 1.6f;
            light.range = layout.halfWidth * 1.35f * rangeMult;
        }

        GameObject centerLightObj = new GameObject("RoomLight_Center");
        centerLightObj.transform.SetParent(parent, false);
        centerLightObj.transform.localPosition = new Vector3(0f, layout.isBossArena ? 6.5f : 5f, 0f);
        Light center = centerLightObj.AddComponent<Light>();
        center.type = LightType.Point;
        center.color = layout.isBossArena ? layout.accentTint : layout.accentLightColor;
        center.intensity = layout.isBossArena ? 3.4f : 2.2f;
        center.range = layout.PlayableRadius * (layout.isBossArena ? 2.2f : 1.6f);

        if (layout.isBossArena)
        {
            GameObject rim = new GameObject("BossRimLight");
            rim.transform.SetParent(parent, false);
            rim.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            Light rimLight = rim.AddComponent<Light>();
            rimLight.type = LightType.Point;
            rimLight.color = new Color(1f, 0.35f, 0.2f);
            rimLight.intensity = 2.8f;
            rimLight.range = layout.halfWidth * 1.8f;
        }
    }

    private static void CreateBiomeDecor(Transform parent, RoomLayout layout, Material accentMaterial)
    {
        Material bannerMat = MaterialFactory.CreateWallMaterial(layout.accentTint * 1.15f);
        Material brazierMat = MaterialFactory.CreateWallMaterial(new Color(0.9f, 0.45f, 0.15f));
        Material stoneMat = MaterialFactory.CreateWallMaterial(layout.pillarTint * 0.9f);

        for (int i = 0; i < layout.decorPositions.Count; i++)
        {
            Vector3 pos = layout.decorPositions[i];
            int kind = i < layout.decorKinds.Count ? layout.decorKinds[i] : 0;
            float yaw = (i * 47) % 360;

            switch (kind)
            {
                case 0:
                    CreateWall(parent, $"Banner_{i + 1}", new Vector3(pos.x, 2.4f, pos.z),
                        new Vector3(0.12f, 2.8f, 0.9f), bannerMat);
                    break;
                case 1:
                {
                    GameObject brazier = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    brazier.name = $"Brazier_{i + 1}";
                    brazier.transform.SetParent(parent, false);
                    brazier.transform.localPosition = new Vector3(pos.x, 0.55f, pos.z);
                    brazier.transform.localScale = new Vector3(0.7f, 0.55f, 0.7f);
                    Object.Destroy(brazier.GetComponent<Collider>());
                    ApplyMaterial(brazier, brazierMat);
                    GameObject flame = new GameObject($"BrazierLight_{i + 1}");
                    flame.transform.SetParent(brazier.transform, false);
                    flame.transform.localPosition = new Vector3(0f, 1.1f, 0f);
                    Light fire = flame.AddComponent<Light>();
                    fire.type = LightType.Point;
                    fire.color = layout.primaryLightColor;
                    fire.intensity = 1.4f;
                    fire.range = 7f;
                    break;
                }
                case 2:
                    CreateWall(parent, $"BrokenColumn_{i + 1}", new Vector3(pos.x, 1.1f, pos.z),
                        new Vector3(0.55f, 2.2f, 0.55f), stoneMat);
                    break;
                default:
                    GameObject rug = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    rug.name = $"Rug_{i + 1}";
                    rug.transform.SetParent(parent, false);
                    rug.transform.localPosition = new Vector3(pos.x, 0.06f, pos.z);
                    rug.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                    rug.transform.localScale = new Vector3(2.4f, 0.08f, 1.6f);
                    Object.Destroy(rug.GetComponent<Collider>());
                    ApplyMaterial(rug, accentMaterial);
                    break;
            }
        }

        if (layout.isBossArena)
        {
            CreateWall(parent, "BossSigil", new Vector3(0f, 0.08f, 0f),
                new Vector3(6f, 0.12f, 6f), MaterialFactory.CreateWallMaterial(layout.accentTint * 1.4f));
        }
    }

    private static void BuildCorridor(Transform parent, RoomLayout layout, Material wallMaterial)
    {
        float corridorCenterZ = layout.halfDepth + CorridorLength * 0.5f;
        float sideOffset = (DoorWidth + 2f) * 0.5f + 0.5f;

        CreateWall(parent, "Corridor_West", new Vector3(-sideOffset, WallHeight, corridorCenterZ),
            new Vector3(WallThickness, WallScaleY, CorridorLength), wallMaterial);
        CreateWall(parent, "Corridor_East", new Vector3(sideOffset, WallHeight, corridorCenterZ),
            new Vector3(WallThickness, WallScaleY, CorridorLength), wallMaterial);
    }

    private static void CreateWalls(Transform parent, RoomLayout layout, bool southEntry, bool northExit, Material material)
    {
        float width = layout.halfWidth;
        float depth = layout.halfDepth;

        CreateWall(parent, "East_Wall", new Vector3(width, WallHeight, 0f),
            new Vector3(WallThickness, WallScaleY, depth * 2f), material);
        CreateWall(parent, "West_Wall", new Vector3(-width, WallHeight, 0f),
            new Vector3(WallThickness, WallScaleY, depth * 2f), material);

        if (southEntry)
            CreateDoorWall(parent, "South", -depth, width, material);
        else
            CreateWall(parent, "South_Wall", new Vector3(0f, WallHeight, -depth),
                new Vector3(width * 2f, WallScaleY, WallThickness), material);

        if (northExit)
            CreateDoorWall(parent, "North", depth, width, material);
        else
            CreateWall(parent, "North_Wall", new Vector3(0f, WallHeight, depth),
                new Vector3(width * 2f, WallScaleY, WallThickness), material);
    }

    private static void CreateDoorWall(Transform parent, string side, float z, float roomHalfWidth, Material material)
    {
        float segmentWidth = roomHalfWidth - DoorWidth * 0.5f;
        float leftCenterX = -(DoorWidth * 0.5f + segmentWidth * 0.5f);
        float rightCenterX = -leftCenterX;

        CreateWall(parent, $"Wall_{side}_Left", new Vector3(leftCenterX, WallHeight, z),
            new Vector3(segmentWidth, WallScaleY, WallThickness), material);
        CreateWall(parent, $"Wall_{side}_Right", new Vector3(rightCenterX, WallHeight, z),
            new Vector3(segmentWidth, WallScaleY, WallThickness), material);
        CreateWall(parent, $"Wall_{side}_Header", new Vector3(0f, WallScaleY * 0.5f + 0.5f, z),
            new Vector3(DoorWidth, 1.5f, WallThickness), material);
    }

    private static void CreatePillars(Transform parent, RoomLayout layout, Material material)
    {
        for (int i = 0; i < layout.pillarPositions.Count; i++)
        {
            Vector3 pos = layout.pillarPositions[i];
            float height = 2.5f + (i % 3) * 0.8f;

            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = $"Pillar_{i + 1}";
            pillar.tag = "Wall";
            pillar.transform.SetParent(parent, false);
            pillar.transform.localPosition = new Vector3(pos.x, height * 0.5f, pos.z);
            pillar.transform.localScale = new Vector3(1.4f, height * 0.5f, 1.4f);
            ApplyMaterial(pillar, material);
            pillar.AddComponent<OcclusionFadeTarget>();
        }
    }

    private static void CreateObstacles(Transform parent, RoomLayout layout, Material material)
    {
        for (int i = 0; i < layout.obstaclePositions.Count; i++)
        {
            Vector3 pos = layout.obstaclePositions[i];
            PrimitiveType type = i % 2 == 0 ? PrimitiveType.Cube : PrimitiveType.Cylinder;

            GameObject obstacle = GameObject.CreatePrimitive(type);
            obstacle.name = $"Rubble_{i + 1}";
            obstacle.tag = "Wall";
            obstacle.transform.SetParent(parent, false);
            obstacle.transform.localPosition = new Vector3(pos.x, 0.75f, pos.z);
            obstacle.transform.localScale = new Vector3(1.8f, 1.5f, 1.8f);
            obstacle.transform.localRotation = Quaternion.Euler(0f, (i * 37) % 360, 0f);
            ApplyMaterial(obstacle, material);
            obstacle.AddComponent<OcclusionFadeTarget>();
        }
    }

    private static void CreateShapeAccent(Transform parent, RoomLayout layout, Material material)
    {
        switch (layout.shape)
        {
            case RoomShape.LShape:
                CreateWall(parent, "LShape_Wall_A", new Vector3(-layout.halfWidth * 0.5f, WallHeight, 0f),
                    new Vector3(WallThickness, WallScaleY, layout.halfDepth), material);
                CreateWall(parent, "LShape_Wall_B", new Vector3(0f, WallHeight, -layout.halfDepth * 0.5f),
                    new Vector3(layout.halfWidth, WallScaleY, WallThickness), material);
                break;
            case RoomShape.Cross:
                CreateWall(parent, "Cross_Spine_X", new Vector3(0f, WallHeight, 0f),
                    new Vector3(layout.halfWidth * 1.4f, WallScaleY, WallThickness * 1.5f), material);
                CreateWall(parent, "Cross_Spine_Z", new Vector3(0f, WallHeight, 0f),
                    new Vector3(WallThickness * 1.5f, WallScaleY, layout.halfDepth * 1.4f), material);
                break;
            case RoomShape.Arena:
                CreateWall(parent, "Arena_InnerNorth", new Vector3(0f, WallHeight, layout.halfDepth * 0.45f),
                    new Vector3(layout.halfWidth * 0.9f, WallScaleY, WallThickness), material);
                CreateWall(parent, "Arena_InnerSouth", new Vector3(0f, WallHeight, -layout.halfDepth * 0.45f),
                    new Vector3(layout.halfWidth * 0.9f, WallScaleY, WallThickness), material);
                CreateWall(parent, "Arena_InnerEast", new Vector3(layout.halfWidth * 0.45f, WallHeight, 0f),
                    new Vector3(WallThickness, WallScaleY, layout.halfDepth * 0.9f), material);
                CreateWall(parent, "Arena_InnerWest", new Vector3(-layout.halfWidth * 0.45f, WallHeight, 0f),
                    new Vector3(WallThickness, WallScaleY, layout.halfDepth * 0.9f), material);
                break;
        }
    }

    private static void CreateWall(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.tag = "Wall";
        int wallLayer = LayerMask.NameToLayer("Wall");
        if (wallLayer >= 0) wall.layer = wallLayer;
        wall.transform.SetParent(parent, false);
        wall.transform.localPosition = localPosition;
        wall.transform.localScale = localScale;
        ApplyMaterial(wall, material);
        wall.AddComponent<OcclusionFadeTarget>();
    }

    private static GameObject CreateDoorBlocker(Transform parent, string name, Vector3 localPosition, Material material)
    {
        GameObject blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        blocker.name = name;
        blocker.transform.SetParent(parent, false);
        blocker.transform.localPosition = localPosition;
        blocker.transform.localScale = new Vector3(DoorWidth + 0.75f, 5.5f, 2f);
        ApplyMaterial(blocker, material);
        blocker.SetActive(false);
        return blocker;
    }

    private static Transform CreateExitTeleporter(Transform parent, Vector3 localPosition, Vector3 triggerSize)
    {
        GameObject teleporter = new GameObject("Exit_Teleporter");
        teleporter.transform.SetParent(parent, false);
        teleporter.transform.localPosition = localPosition;

        BoxCollider trigger = teleporter.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = triggerSize;

        teleporter.AddComponent<DoorTransition>();
        return teleporter.transform;
    }

    private static void CreateEntryTrigger(Transform parent, Room room, RoomLayout layout, bool southEntry)
    {
        float entryZ = southEntry ? -layout.halfDepth + 6f : -3f;
        float triggerDepth = southEntry ? 10f : Mathf.Min(layout.halfDepth * 1.6f, 18f);

        GameObject triggerObject = new GameObject("RoomTrigger");
        triggerObject.transform.SetParent(parent, false);
        triggerObject.transform.localPosition = new Vector3(0f, 3f, entryZ);

        BoxCollider trigger = triggerObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(Mathf.Min(layout.halfWidth * 1.6f, 20f), 6f, triggerDepth);

        RoomTrigger roomTrigger = triggerObject.AddComponent<RoomTrigger>();
        roomTrigger.AssignRoom(room);
    }

    private static Transform CreateChild(Transform parent, string name, Vector3 localPosition)
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(parent, false);
        child.transform.localPosition = localPosition;
        return child.transform;
    }

    private static Material sharedTrimMaterial;
    private static Material sharedBackdropMaterial;
    private static Shader cachedLitShader;

    private static Material GetSharedTrimMaterial()
    {
        if (sharedTrimMaterial == null)
            sharedTrimMaterial = MaterialFactory.CreateWallMaterial(new Color(0.28f, 0.32f, 0.42f));
        return sharedTrimMaterial;
    }

    private static Material GetSharedBackdropMaterial()
    {
        if (sharedBackdropMaterial == null)
            sharedBackdropMaterial = MaterialFactory.CreateWallMaterial(new Color(0.1f, 0.12f, 0.18f));
        return sharedBackdropMaterial;
    }

    private static Material GetTintedWallMaterial(Color tint)
    {
        return MaterialFactory.CreateWallMaterial(tint);
    }

    private static Material CreateTintedMaterial(Material baseMaterial, Color tint)
    {
        if (cachedLitShader == null)
        {
            cachedLitShader = Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Unlit/Color")
                ?? FindFallbackShader();
        }

        Material material = new Material(cachedLitShader);
        material.color = tint;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", tint);
        return material;
    }

    private static Shader FindFallbackShader()
    {
        return Shader.Find("Standard") ?? Shader.Find("Diffuse");
    }

    private static void ApplyMaterial(GameObject target, Material material)
    {
        if (material == null)
            return;

        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;
    }
}
