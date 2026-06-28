using System.Collections.Generic;
using UnityEngine;

public enum RoomShape
{
    Rectangle,
    LShape,
    Cross,
    Arena
}

public enum RoomBiomeTheme
{
    SyntaxHalls,
    NullVoid,
    StackCrypt,
    MemoryVault,
    ConcurrentLabyrinth,
    BossArena,
    ServerRoom,
    DigitalSpace
}

public class RoomLayout
{
    public RoomShape shape;
    public RoomBiomeTheme biome = RoomBiomeTheme.SyntaxHalls;
    public float halfWidth;
    public float halfDepth;
    public float pillarRadius = 0.6f;
    public float obstacleRadius = 1.2f;
    public bool isBossArena;

    public readonly List<Vector3> pillarPositions = new List<Vector3>();
    public readonly List<Vector3> obstaclePositions = new List<Vector3>();
    public readonly List<Vector3> blockedPositions = new List<Vector3>();
    public readonly List<Vector3> decorPositions = new List<Vector3>();
    public readonly List<int> decorKinds = new List<int>();

    public Color floorTint = Color.white;
    public Color pillarTint = new Color(0.55f, 0.52f, 0.48f);
    public Color accentTint = new Color(0.35f, 0.33f, 0.38f);
    public Color primaryLightColor = new Color(1f, 0.95f, 0.85f);
    public Color accentLightColor = new Color(0.9f, 0.95f, 1f);

    public float PlayableRadius => Mathf.Min(halfWidth, halfDepth) - 2f;

    public bool IsInsidePlayableArea(Vector3 localPosition)
    {
        if (Mathf.Abs(localPosition.x) > halfWidth - 1.5f || Mathf.Abs(localPosition.z) > halfDepth - 1.5f)
            return false;

        switch (shape)
        {
            case RoomShape.LShape:
                // Missing southwest quadrant.
                return !(localPosition.x < 0f && localPosition.z < 0f);
            case RoomShape.Cross:
                bool inCenterBand = Mathf.Abs(localPosition.x) < halfWidth * 0.35f || Mathf.Abs(localPosition.z) < halfDepth * 0.35f;
                return inCenterBand;
            case RoomShape.Arena:
                float inner = 0.45f;
                bool inOuterRing = Mathf.Abs(localPosition.x) > halfWidth * inner || Mathf.Abs(localPosition.z) > halfDepth * inner;
                bool inCenter = localPosition.magnitude < Mathf.Min(halfWidth, halfDepth) * 0.28f;
                return inOuterRing || inCenter;
            default:
                return true;
        }
    }

    public bool IsInsideBlockedZone(Vector3 localPosition)
    {
        if (shape == RoomShape.Arena)
        {
            float inner = 0.45f;
            bool insideInnerSquare = Mathf.Abs(localPosition.x) < halfWidth * inner
                && Mathf.Abs(localPosition.z) < halfDepth * inner;
            bool outsideCenter = localPosition.magnitude >= Mathf.Min(halfWidth, halfDepth) * 0.28f;
            if (insideInnerSquare && outsideCenter)
                return true;
        }

        if (shape == RoomShape.Cross)
        {
            bool inCenterDeadZone = Mathf.Abs(localPosition.x) < halfWidth * 0.18f
                && Mathf.Abs(localPosition.z) < halfDepth * 0.18f;
            if (inCenterDeadZone)
                return true;
        }

        return false;
    }
}
