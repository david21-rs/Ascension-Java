// Shared helpers for detecting walkable floor colliders and layer.
using UnityEngine;

public static class GroundUtility
{
    private static int groundLayer = -2;
    private static bool initialized;

    public static int GroundLayer
    {
        get
        {
            EnsureInitialized();
            return groundLayer;
        }
    }

    public static bool IsGround(Collider collider)
    {
        if (collider == null) return false;
        EnsureInitialized();
        if (groundLayer >= 0 && collider.gameObject.layer == groundLayer)
            return true;

        string name = collider.gameObject.name;
        return name == "Floor" || name == "HubFloor";
    }

    public static bool IsGround(GameObject obj)
    {
        if (obj == null) return false;
        EnsureInitialized();
        if (groundLayer >= 0 && obj.layer == groundLayer)
            return true;

        return obj.name == "Floor" || obj.name == "HubFloor";
    }

    public static void MarkAsGround(GameObject obj)
    {
        if (obj == null) return;
        EnsureInitialized();

        if (groundLayer >= 0)
            obj.layer = groundLayer;
    }

    private static void EnsureInitialized()
    {
        if (initialized) return;
        initialized = true;
        groundLayer = LayerMask.NameToLayer("Ground");
    }
}
