// Grid-based checks that spawn points and layouts stay reachable.
using System.Collections.Generic;
using UnityEngine;

public static class SpawnValidator
{
    private const float CellSize = 1.5f;
    private const float AgentRadius = 0.85f;
    private const float FloorProbeHeight = 2f;

    private static int wallMask = -1;

    private static int WallMask
    {
        get
        {
            if (wallMask < 0)
                wallMask = LayerMask.GetMask("Wall", "Default");
            return wallMask;
        }
    }

    public static bool IsLayoutConnected(RoomLayout layout)
    {
        if (layout == null)
            return true;

        Vector3 entryLocal = new Vector3(0f, 0f, -layout.halfDepth + 6f);
        Vector3 exitLocal = new Vector3(0f, 0f, layout.halfDepth - 6f);

        if (!layout.IsInsidePlayableArea(entryLocal) || !layout.IsInsidePlayableArea(exitLocal))
            return false;

        HashSet<long> visited = new HashSet<long>();
        Queue<Vector2> queue = new Queue<Vector2>();
        queue.Enqueue(new Vector2(entryLocal.x, entryLocal.z));
        visited.Add(PackCell(entryLocal.x, entryLocal.z));

        int maxSteps = Mathf.CeilToInt((layout.halfWidth * 2f + layout.halfDepth * 2f) / CellSize) * 8;
        int steps = 0;

        while (queue.Count > 0 && steps < maxSteps)
        {
            steps++;
            Vector2 cell = queue.Dequeue();

            if (Vector2.Distance(cell, new Vector2(exitLocal.x, exitLocal.z)) < CellSize * 1.5f)
                return true;

            foreach (Vector2 neighbor in GetNeighborCells(cell))
            {
                Vector3 local = new Vector3(neighbor.x, 0f, neighbor.y);
                if (!layout.IsInsidePlayableArea(local) || layout.IsInsideBlockedZone(local))
                    continue;

                if (!HasLayoutClearance(local, layout))
                    continue;

                long key = PackCell(neighbor.x, neighbor.y);
                if (visited.Add(key))
                    queue.Enqueue(neighbor);
            }
        }

        return false;
    }

    public static HashSet<long> ComputeReachableCells(Vector3 roomCenter, RoomLayout layout, Vector3 entryWorld)
    {
        HashSet<long> reachable = new HashSet<long>();
        if (layout == null)
            return reachable;

        Vector3 entryLocal = entryWorld - roomCenter;
        Vector2 start = new Vector2(entryLocal.x, entryLocal.z);
        long startKey = PackCell(start.x, start.y);
        reachable.Add(startKey);

        Queue<Vector2> queue = new Queue<Vector2>();
        queue.Enqueue(start);

        int maxSteps = Mathf.CeilToInt((layout.halfWidth * 2f + layout.halfDepth * 2f) / CellSize) * 12;
        int steps = 0;

        while (queue.Count > 0 && steps < maxSteps)
        {
            steps++;
            Vector2 cell = queue.Dequeue();

            foreach (Vector2 neighbor in GetNeighborCells(cell))
            {
                long key = PackCell(neighbor.x, neighbor.y);
                if (reachable.Contains(key))
                    continue;

                Vector3 local = new Vector3(neighbor.x, 0f, neighbor.y);
                if (!layout.IsInsidePlayableArea(local) || layout.IsInsideBlockedZone(local))
                    continue;

                if (!HasLayoutClearance(local, layout))
                    continue;

                Vector3 world = roomCenter + local;
                if (!IsWalkableWorld(world))
                    continue;

                reachable.Add(key);
                queue.Enqueue(neighbor);
            }
        }

        return reachable;
    }

    public static bool IsValidSpawnPosition(
        Vector3 position,
        Vector3 roomCenter,
        RoomLayout layout,
        Vector3 entryPoint,
        Vector3 exitPoint,
        float entrySafeRadius,
        float exitSafeRadius,
        float minSpacing,
        IReadOnlyList<Vector3> usedPositions,
        HashSet<long> reachableCells)
    {
        Vector3 flatPos = new Vector3(position.x, 0f, position.z);
        Vector3 flatEntry = new Vector3(entryPoint.x, 0f, entryPoint.z);
        Vector3 flatExit = new Vector3(exitPoint.x, 0f, exitPoint.z);

        if (Vector3.Distance(flatPos, flatEntry) < entrySafeRadius)
            return false;

        if (Vector3.Distance(flatPos, flatExit) < exitSafeRadius)
            return false;

        if (layout != null)
        {
            Vector3 local = position - roomCenter;
            if (!layout.IsInsidePlayableArea(local) || layout.IsInsideBlockedZone(local))
                return false;

            if (!HasLayoutClearance(local, layout))
                return false;
        }

        foreach (Vector3 used in usedPositions)
        {
            if (Vector3.Distance(position, used) < minSpacing)
                return false;
        }

        if (!IsWalkableWorld(position))
            return false;

        if (reachableCells != null && reachableCells.Count > 0)
        {
            Vector3 local = position - roomCenter;
            if (!reachableCells.Contains(PackCell(local.x, local.z)))
                return false;
        }

        return true;
    }

    public static bool TryFindNearPosition(
        Vector3 desired,
        Vector3 roomCenter,
        RoomLayout layout,
        Vector3 entryPoint,
        Vector3 exitPoint,
        float entrySafeRadius,
        float exitSafeRadius,
        float minSpacing,
        IReadOnlyList<Vector3> usedPositions,
        HashSet<long> reachableCells,
        float searchRadius,
        int maxAttempts,
        out Vector3 position)
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 offset = attempt == 0
                ? Vector2.zero
                : Random.insideUnitCircle * searchRadius * (attempt / (float)maxAttempts);
            Vector3 candidate = desired + new Vector3(offset.x, 0f, offset.y);
            candidate.y = desired.y;

            if (IsValidSpawnPosition(candidate, roomCenter, layout, entryPoint, exitPoint,
                    entrySafeRadius, exitSafeRadius, minSpacing, usedPositions, reachableCells))
            {
                position = candidate;
                return true;
            }
        }

        position = desired;
        return false;
    }

    public static bool IsWalkableWorld(Vector3 worldPosition)
    {
        Vector3 probe = worldPosition + Vector3.up * FloorProbeHeight;
        if (Physics.CheckSphere(probe, AgentRadius, WallMask, QueryTriggerInteraction.Ignore))
            return false;

        if (Physics.Raycast(probe, Vector3.down, out RaycastHit hit, FloorProbeHeight + 1f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider != null && hit.collider.CompareTag("Wall"))
                return false;
        }

        return true;
    }

    private static bool HasLayoutClearance(Vector3 localPosition, RoomLayout layout)
    {
        foreach (Vector3 blocked in layout.blockedPositions)
        {
            float minDist = layout.pillarRadius + AgentRadius;
            foreach (Vector3 obstacle in layout.obstaclePositions)
            {
                if (Vector3.Distance(blocked, obstacle) < 0.1f)
                {
                    minDist = layout.obstacleRadius + AgentRadius;
                    break;
                }
            }

            if (Vector3.Distance(
                    new Vector3(localPosition.x, 0f, localPosition.z),
                    new Vector3(blocked.x, 0f, blocked.z)) < minDist)
                return false;
        }

        return true;
    }

    private static IEnumerable<Vector2> GetNeighborCells(Vector2 cell)
    {
        yield return cell + new Vector2(CellSize, 0f);
        yield return cell + new Vector2(-CellSize, 0f);
        yield return cell + new Vector2(0f, CellSize);
        yield return cell + new Vector2(0f, -CellSize);
        yield return cell + new Vector2(CellSize, CellSize);
        yield return cell + new Vector2(-CellSize, CellSize);
        yield return cell + new Vector2(CellSize, -CellSize);
        yield return cell + new Vector2(-CellSize, -CellSize);
    }

    private static long PackCell(float x, float z)
    {
        int ix = Mathf.RoundToInt(x / CellSize);
        int iz = Mathf.RoundToInt(z / CellSize);
        return ((long)ix << 32) | (uint)iz;
    }
}
