// Drops code fragment pickups when enemies die.
using UnityEngine;

public class FragmentSpawner : MonoBehaviour
{
    public static FragmentSpawner Instance { get; private set; }

    [SerializeField] private GameObject fragmentPrefab;
    [SerializeField] private int minFragments = 1;
    [SerializeField] private int maxFragments = 2;
    [SerializeField] private int maxPlacementAttempts = 12;

    public void ConfigurePrefab(GameObject prefab) => fragmentPrefab = prefab;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    void OnEnable() => EnemyEvents.OnEnemyKilled += HandleEnemyKilled;
    void OnDisable() => EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;

    public static void SpawnPickup(Vector3 position, int value)
    {
        if (Instance != null)
            Instance.SpawnAt(position, value);
    }

    public void SpawnAt(Vector3 position, int value)
    {
        if (fragmentPrefab == null) return;

        GameObject pickup = Instantiate(fragmentPrefab, position, Quaternion.identity);
        pickup.SetActive(true);
        CodeFragment fragment = pickup.GetComponent<CodeFragment>();
        if (fragment != null)
            fragment.Configure(value);
    }

    private void HandleEnemyKilled(GameObject enemy)
    {
        if (enemy == null || fragmentPrefab == null) return;

        int count = Random.Range(minFragments, maxFragments + 1);
        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = FindWalkablePosition(enemy.transform.position);
            SpawnAt(spawnPos, 2);
        }
    }

    private Vector3 FindWalkablePosition(Vector3 origin)
    {
        for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
        {
            Vector3 offset = Random.insideUnitSphere * 0.6f;
            offset.y = 0.3f;
            Vector3 candidate = origin + offset;

            if (SpawnValidator.IsWalkableWorld(candidate))
                return candidate;
        }

        return origin + Vector3.up * 0.3f;
    }
}
