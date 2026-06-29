
// Keeps the player at a consistent height above walkable floor surfaces.
using UnityEngine;

public static class PlayerFloorSnap
{
    public const float DefaultHeightAboveFloor = 1f;

    private static int groundLayerMask = -1;
    private static readonly Vector3[] FootSampleOffsets =
    {
        Vector3.zero,
        new Vector3(0.22f, 0f, 0f),
        new Vector3(-0.22f, 0f, 0f),
        new Vector3(0f, 0f, 0.22f),
        new Vector3(0f, 0f, -0.22f)
    };

    public static void Snap(Transform target)
    {
        if (target == null) return;

        float centerHeight = GetCapsuleCenterHeight(target);
        float floorY = ProbeFloorHeight(target);
        Vector3 pos = target.position;
        pos.y = floorY + centerHeight;

        ApplyPosition(target, pos);
    }

    public static void ApplyPosition(Transform target, Vector3 worldPosition)
    {
        if (target == null) return;

        target.position = worldPosition;

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.position = worldPosition;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.angularVelocity = Vector3.zero;
        }
    }

    public static float ProbeFloorHeight(Transform target)
    {
        if (target == null) return 0f;

        float feetY = GetFeetHeight(target);
        Vector3 basePos = target.position;
        float bestY = float.NegativeInfinity;
        int hits = 0;
        float sumY = 0f;

        foreach (Vector3 offset in FootSampleOffsets)
        {
            Vector3 sample = new Vector3(basePos.x + offset.x, feetY, basePos.z + offset.z);
            if (TryGetFloorBelow(sample, feetY + 0.35f, out float floorY))
            {
                sumY += floorY;
                hits++;
                if (floorY > bestY)
                    bestY = floorY;
            }
        }

        if (hits > 0)
            return sumY / hits;

        if (TryGetFloorBelow(basePos, feetY + 50f, out float fallbackY))
            return fallbackY;

        return 0f;
    }

    public static float GetCapsuleCenterHeight(Transform target)
    {
        if (target == null) return DefaultHeightAboveFloor;

        CapsuleCollider capsule = target.GetComponent<CapsuleCollider>();
        if (capsule == null) return DefaultHeightAboveFloor;

        float scaleY = Mathf.Abs(target.lossyScale.y);
        return (capsule.center.y + capsule.height * 0.5f) * scaleY;
    }

    public static float GetFeetHeight(Transform target)
    {
        if (target == null) return 0f;

        CapsuleCollider capsule = target.GetComponent<CapsuleCollider>();
        if (capsule == null)
            return target.position.y - DefaultHeightAboveFloor;

        float scaleY = Mathf.Abs(target.lossyScale.y);
        return target.position.y + (capsule.center.y - capsule.height * 0.5f) * scaleY;
    }

    public static float GetFloorHeightAt(Vector3 worldPosition, float maxSurfaceY = float.MaxValue)
    {
        return TryGetFloorBelow(new Vector3(worldPosition.x, maxSurfaceY, worldPosition.z), maxSurfaceY + 50f, out float floorY)
            ? floorY
            : 0f;
    }

    private static bool TryGetFloorBelow(Vector3 feetPosition, float maxSurfaceY, out float floorY)
    {
        floorY = float.NegativeInfinity;
        EnsureGroundMask();

        Vector3 origin = new Vector3(feetPosition.x, Mathf.Min(maxSurfaceY, feetPosition.y + 0.35f), feetPosition.z);
        float castDistance = 4f;

        if (groundLayerMask != 0 &&
            Physics.Raycast(origin, Vector3.down, out RaycastHit groundHit, castDistance, groundLayerMask, QueryTriggerInteraction.Ignore) &&
            IsWalkableFloorHit(groundHit) &&
            groundHit.point.y <= maxSurfaceY + 0.05f)
        {
            floorY = groundHit.point.y;
            return true;
        }

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit anyHit, castDistance, Physics.AllLayers, QueryTriggerInteraction.Ignore) &&
            IsWalkableFloorHit(anyHit) &&
            GroundUtility.IsGround(anyHit.collider) &&
            anyHit.point.y <= maxSurfaceY + 0.05f)
        {
            floorY = anyHit.point.y;
            return true;
        }

        Vector3 highOrigin = new Vector3(feetPosition.x, 40f, feetPosition.z);
        float longCast = 120f;
        if (groundLayerMask != 0)
        {
            RaycastHit[] hits = Physics.RaycastAll(highOrigin, Vector3.down, longCast, groundLayerMask, QueryTriggerInteraction.Ignore);
            float closestBelow = float.NegativeInfinity;
            foreach (RaycastHit hit in hits)
            {
                if (!IsWalkableFloorHit(hit)) continue;
                if (hit.point.y > maxSurfaceY + 0.05f) continue;
                if (hit.point.y > closestBelow)
                    closestBelow = hit.point.y;
            }

            if (closestBelow > float.NegativeInfinity)
            {
                floorY = closestBelow;
                return true;
            }
        }

        RaycastHit[] namedHits = Physics.RaycastAll(highOrigin, Vector3.down, longCast, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        float bestNamed = float.NegativeInfinity;
        foreach (RaycastHit hit in namedHits)
        {
            if (!IsWalkableFloorHit(hit)) continue;
            if (!GroundUtility.IsGround(hit.collider)) continue;
            if (hit.point.y > maxSurfaceY + 0.05f) continue;
            if (hit.point.y > bestNamed)
                bestNamed = hit.point.y;
        }

        if (bestNamed > float.NegativeInfinity)
        {
            floorY = bestNamed;
            return true;
        }

        return false;
    }

    private static bool IsWalkableFloorHit(RaycastHit hit)
    {
        if (hit.collider == null) return false;
        if (hit.normal.y < 0.85f) return false;
        if (hit.collider.isTrigger) return false;
        if (hit.collider.CompareTag("Wall") || hit.collider.CompareTag("Enemy") || hit.collider.CompareTag("Player"))
            return false;
        return GroundUtility.IsGround(hit.collider);
    }

    private static void EnsureGroundMask()
    {
        if (groundLayerMask >= 0) return;
        int ground = LayerMask.NameToLayer("Ground");
        groundLayerMask = ground >= 0 ? 1 << ground : 0;
    }
}
