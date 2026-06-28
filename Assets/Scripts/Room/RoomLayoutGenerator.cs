using System.Collections.Generic;
using UnityEngine;

public static class RoomLayoutGenerator
{
    private const float MinHalfSize = 22f;
    private const float MaxHalfSize = 32f;
    private const float MinFeatureSpacing = 3.5f;
    private const float DoorSafeRadius = 5f;

    public static RoomLayout Generate(System.Random random, int roomIndex)
    {
        return GenerateThemed(random, roomIndex, RoomBiomeTheme.SyntaxHalls, RoomEncounterPhase.Mix, false);
    }

    public static RoomLayout GenerateThemed(
        System.Random random,
        int roomIndex,
        RoomBiomeTheme biome,
        RoomEncounterPhase phase,
        bool bossArena)
    {
        return GenerateThemed(random, roomIndex, biome, phase, bossArena, 0);
    }

    private static RoomLayout GenerateThemed(
        System.Random random,
        int roomIndex,
        RoomBiomeTheme biome,
        RoomEncounterPhase phase,
        bool bossArena,
        int retryDepth)
    {
        const int maxRetries = 12;
        if (retryDepth > maxRetries)
        {
            Debug.LogWarning($"RoomLayoutGenerator: connectivity retries exceeded for room {roomIndex}; using simplified layout.");
            return CreateFallbackLayout(random, biome, phase, bossArena);
        }
        ApplyBiomePalette(biome, out Color floor, out Color pillar, out Color accent, out Color warm, out Color cool);

        RoomLayout layout = new RoomLayout
        {
            biome = bossArena ? RoomBiomeTheme.BossArena : biome,
            shape = PickShape(random, roomIndex, phase, bossArena),
            halfWidth = Mathf.Lerp(MinHalfSize, MaxHalfSize, (float)random.NextDouble()),
            halfDepth = Mathf.Lerp(MinHalfSize, MaxHalfSize, (float)random.NextDouble()),
            floorTint = floor,
            pillarTint = pillar,
            accentTint = accent,
            primaryLightColor = warm,
            accentLightColor = cool,
            isBossArena = bossArena
        };

        if (bossArena)
        {
            layout.halfWidth = Mathf.Max(layout.halfWidth, 28f);
            layout.halfDepth = Mathf.Max(layout.halfDepth, 28f);
            layout.shape = RoomShape.Arena;
        }

        int pillarCount = phase == RoomEncounterPhase.Intro ? random.Next(2, 5) : random.Next(3, 9);
        int obstacleCount = phase == RoomEncounterPhase.Mix ? random.Next(2, 6) : random.Next(1, 4);
        int decorCount = random.Next(4, 10);

        PlaceFeatures(random, layout, pillarCount, layout.pillarPositions, layout.pillarRadius);

        foreach (Vector3 pillarPos in layout.pillarPositions)
            layout.blockedPositions.Add(pillarPos);

        PlaceObstacles(random, layout, obstacleCount);
        PlaceDecor(random, layout, decorCount);

        if (!SpawnValidator.IsLayoutConnected(layout))
            return GenerateThemed(random, roomIndex + 17, biome, phase, bossArena, retryDepth + 1);

        return layout;
    }

    private static RoomLayout CreateFallbackLayout(
        System.Random random,
        RoomBiomeTheme biome,
        RoomEncounterPhase phase,
        bool bossArena)
    {
        ApplyBiomePalette(biome, out Color floor, out Color pillar, out Color accent, out Color warm, out Color cool);

        RoomLayout layout = new RoomLayout
        {
            biome = bossArena ? RoomBiomeTheme.BossArena : biome,
            shape = RoomShape.Rectangle,
            halfWidth = 24f,
            halfDepth = 24f,
            floorTint = floor,
            pillarTint = pillar,
            accentTint = accent,
            primaryLightColor = warm,
            accentLightColor = cool,
            isBossArena = bossArena
        };

        int pillarCount = phase == RoomEncounterPhase.Intro ? 2 : 3;
        PlaceFeatures(random, layout, pillarCount, layout.pillarPositions, layout.pillarRadius);
        foreach (Vector3 pillarPos in layout.pillarPositions)
            layout.blockedPositions.Add(pillarPos);

        return layout;
    }

    private static void ApplyBiomePalette(
        RoomBiomeTheme biome,
        out Color floor,
        out Color pillar,
        out Color accent,
        out Color warm,
        out Color cool)
    {
        switch (biome)
        {
            case RoomBiomeTheme.NullVoid:
                floor = new Color(0.12f, 0.14f, 0.22f);
                pillar = new Color(0.2f, 0.24f, 0.34f);
                accent = new Color(0.35f, 0.55f, 0.95f);
                warm = new Color(0.55f, 0.7f, 1f);
                cool = new Color(0.3f, 0.45f, 0.9f);
                break;
            case RoomBiomeTheme.StackCrypt:
                floor = new Color(0.2f, 0.16f, 0.14f);
                pillar = new Color(0.34f, 0.28f, 0.24f);
                accent = new Color(0.75f, 0.42f, 0.18f);
                warm = new Color(1f, 0.72f, 0.42f);
                cool = new Color(0.85f, 0.5f, 0.25f);
                break;
            case RoomBiomeTheme.MemoryVault:
                floor = new Color(0.16f, 0.2f, 0.18f);
                pillar = new Color(0.28f, 0.36f, 0.3f);
                accent = new Color(0.45f, 0.85f, 0.55f);
                warm = new Color(0.75f, 1f, 0.8f);
                cool = new Color(0.5f, 0.9f, 0.65f);
                break;
            case RoomBiomeTheme.ConcurrentLabyrinth:
                floor = new Color(0.18f, 0.14f, 0.22f);
                pillar = new Color(0.3f, 0.24f, 0.36f);
                accent = new Color(0.75f, 0.45f, 0.95f);
                warm = new Color(0.9f, 0.65f, 1f);
                cool = new Color(0.65f, 0.4f, 0.95f);
                break;
            case RoomBiomeTheme.BossArena:
                floor = new Color(0.22f, 0.1f, 0.1f);
                pillar = new Color(0.38f, 0.16f, 0.14f);
                accent = new Color(0.95f, 0.28f, 0.18f);
                warm = new Color(1f, 0.55f, 0.3f);
                cool = new Color(1f, 0.35f, 0.2f);
                break;
            case RoomBiomeTheme.ServerRoom:
                floor = new Color(0.08f, 0.1f, 0.14f);
                pillar = new Color(0.15f, 0.18f, 0.22f);
                accent = new Color(0.2f, 0.55f, 0.95f);
                warm = new Color(0.35f, 0.65f, 1f);
                cool = new Color(0.15f, 0.35f, 0.75f);
                break;
            case RoomBiomeTheme.DigitalSpace:
                floor = new Color(0.05f, 0.08f, 0.12f);
                pillar = new Color(0.2f, 0.5f, 0.85f);
                accent = new Color(0.6f, 0.3f, 0.95f);
                warm = new Color(0.5f, 0.8f, 1f);
                cool = new Color(0.35f, 0.55f, 1f);
                break;
            default:
                floor = new Color(0.2f, 0.22f, 0.3f);
                pillar = new Color(0.42f, 0.44f, 0.5f);
                accent = new Color(0.45f, 0.58f, 0.72f);
                warm = new Color(1f, 0.95f, 0.85f);
                cool = new Color(0.85f, 0.92f, 1f);
                break;
        }
    }

    private static RoomBiomeTheme BiomeForCodex(string codexId)
    {
        return codexId switch
        {
            "nullpointer" => RoomBiomeTheme.NullVoid,
            "stackoverflow" => RoomBiomeTheme.StackCrypt,
            "outofmemory" => RoomBiomeTheme.MemoryVault,
            "concurrentmod" => RoomBiomeTheme.ConcurrentLabyrinth,
            _ => RoomBiomeTheme.SyntaxHalls
        };
    }

    public static RoomBiomeTheme GetActBiome(int tierIndex)
    {
        return tierIndex switch
        {
            0 => RoomBiomeTheme.SyntaxHalls,
            1 => RoomBiomeTheme.ServerRoom,
            _ => RoomBiomeTheme.DigitalSpace
        };
    }

    public static RoomBiomeTheme GetBiomeForTierRoom(DungeonTierPlan tier, int roomInTier)
    {
        RoomEncounterPhase phase = DungeonTierPlanner.GetPhase(roomInTier);
        if (phase == RoomEncounterPhase.Boss)
            return RoomBiomeTheme.BossArena;

        if (phase == RoomEncounterPhase.Mix)
            return GetActBiome(tier.tierIndex);

        if (phase == RoomEncounterPhase.Intro)
            return BiomeForCodex(tier.codexIds[DungeonTierPlanner.GetIntroSlot(roomInTier)]);

        return GetActBiome(tier.tierIndex);
    }

    private static RoomShape PickShape(System.Random random, int roomIndex, RoomEncounterPhase phase, bool bossArena)
    {
        if (roomIndex == 0 || phase == RoomEncounterPhase.Intro)
            return RoomShape.Rectangle;

        if (bossArena)
            return RoomShape.Arena;

        RoomShape[] shapes =
        {
            RoomShape.Rectangle,
            RoomShape.LShape,
            RoomShape.Cross,
            RoomShape.Arena
        };

        return shapes[random.Next(shapes.Length)];
    }

    private static void PlaceDecor(System.Random random, RoomLayout layout, int count)
    {
        int attempts = 0;
        int maxAttempts = count * 25;

        while (layout.decorPositions.Count < count && attempts < maxAttempts)
        {
            attempts++;
            float x = Mathf.Lerp(-layout.halfWidth + 3f, layout.halfWidth - 3f, (float)random.NextDouble());
            float z = Mathf.Lerp(-layout.halfDepth + 3f, layout.halfDepth - 3f, (float)random.NextDouble());
            Vector3 candidate = new Vector3(x, 0f, z);

            if (!layout.IsInsidePlayableArea(candidate) || layout.IsInsideBlockedZone(candidate))
                continue;
            if (IsNearDoor(candidate, layout))
                continue;
            if (!HasSpacing(candidate, 1.2f, layout.decorPositions))
                continue;
            if (!HasSpacing(candidate, 1.2f, layout.pillarPositions))
                continue;

            layout.decorPositions.Add(candidate);
            layout.decorKinds.Add(random.Next(0, 4));
        }
    }

    private static void PlaceFeatures(
        System.Random random,
        RoomLayout layout,
        int count,
        List<Vector3> output,
        float featureRadius)
    {
        int attempts = 0;
        int maxAttempts = count * 30;

        while (output.Count < count && attempts < maxAttempts)
        {
            attempts++;

            float x = Mathf.Lerp(-layout.halfWidth + 2f, layout.halfWidth - 2f, (float)random.NextDouble());
            float z = Mathf.Lerp(-layout.halfDepth + 2f, layout.halfDepth - 2f, (float)random.NextDouble());
            Vector3 candidate = new Vector3(x, 0f, z);

            if (!layout.IsInsidePlayableArea(candidate))
                continue;

            if (layout.IsInsideBlockedZone(candidate))
                continue;

            if (IsNearDoor(candidate, layout))
                continue;

            if (!HasSpacing(candidate, featureRadius, output))
                continue;

            output.Add(candidate);
        }
    }

    private static void PlaceObstacles(System.Random random, RoomLayout layout, int count)
    {
        int attempts = 0;
        int maxAttempts = count * 40;

        while (layout.obstaclePositions.Count < count && attempts < maxAttempts)
        {
            attempts++;

            float x = Mathf.Lerp(-layout.halfWidth + 2f, layout.halfWidth - 2f, (float)random.NextDouble());
            float z = Mathf.Lerp(-layout.halfDepth + 2f, layout.halfDepth - 2f, (float)random.NextDouble());
            Vector3 candidate = new Vector3(x, 0f, z);

            if (!layout.IsInsidePlayableArea(candidate))
                continue;

            if (layout.IsInsideBlockedZone(candidate))
                continue;

            if (IsNearDoor(candidate, layout))
                continue;

            if (!HasSpacing(candidate, layout.obstacleRadius, layout.pillarPositions))
                continue;

            if (!HasSpacing(candidate, layout.obstacleRadius, layout.obstaclePositions))
                continue;

            layout.obstaclePositions.Add(candidate);
            layout.blockedPositions.Add(candidate);

            if (!SpawnValidator.IsLayoutConnected(layout))
            {
                layout.obstaclePositions.RemoveAt(layout.obstaclePositions.Count - 1);
                layout.blockedPositions.RemoveAt(layout.blockedPositions.Count - 1);
            }
        }
    }

    private static bool IsNearDoor(Vector3 localPosition, RoomLayout layout)
    {
        if (Mathf.Abs(localPosition.z + layout.halfDepth) < DoorSafeRadius && Mathf.Abs(localPosition.x) < RuntimeRoomBuilder.DoorWidth)
            return true;

        if (Mathf.Abs(localPosition.z - layout.halfDepth) < DoorSafeRadius && Mathf.Abs(localPosition.x) < RuntimeRoomBuilder.DoorWidth)
            return true;

        return false;
    }

    private static bool HasSpacing(Vector3 candidate, float radius, List<Vector3> existing)
    {
        foreach (Vector3 placed in existing)
        {
            if (Vector3.Distance(new Vector3(candidate.x, 0f, candidate.z), new Vector3(placed.x, 0f, placed.z)) < MinFeatureSpacing + radius)
                return false;
        }

        return true;
    }

    // Legacy tint helpers kept for hub / quiz rooms.
    private static Color RandomFloorTint(System.Random random)
    {
        float hue = (float)random.NextDouble();
        Color color = Color.HSVToRGB(hue, 0.18f, 0.52f);
        color.a = 1f;
        return color;
    }

    private static Color RandomPillarTint(System.Random random)
    {
        float value = 0.58f + (float)random.NextDouble() * 0.18f;
        return new Color(value, value * 0.95f, value * 0.9f);
    }

    private static Color RandomAccentTint(System.Random random)
    {
        float hue = (float)random.NextDouble();
        return Color.HSVToRGB(hue, 0.22f, 0.58f);
    }
}
