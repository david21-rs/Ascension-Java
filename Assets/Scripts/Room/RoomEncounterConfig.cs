// Serializable settings passed into Room for one encounter spawn.
using UnityEngine;

[System.Serializable]
public class RoomEncounterConfig
{
    public GameObject[] enemyPrefabs;
    public int minEnemies = 5;
    public int maxEnemies = 9;

    [Range(0f, 2f)]
    public float difficultyWeight = 1f;

    public RoomEncounterPhase phase;
    public int tierIndex;
    public int roomInTier;
    public bool isBossRoom;
    public bool spawnBossElite;
    public string introCodexId;
    public bool spawnRoomFragment;
    public int roomFragmentValue = 5;
}
