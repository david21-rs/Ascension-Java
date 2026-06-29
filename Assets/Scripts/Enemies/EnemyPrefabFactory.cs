
// Builds runtime enemy prefabs when .prefab assets are not assigned.
using UnityEngine;

public static class EnemyPrefabFactory
{
    private static readonly System.Collections.Generic.Dictionary<string, GameObject> cache
        = new System.Collections.Generic.Dictionary<string, GameObject>();

    public static GameObject[] MergeAssignedPrefabs(GameObject[] assigned, GameObject[] factoryRoster)
    {
        if (factoryRoster == null || factoryRoster.Length == 0)
            return assigned;

        if (assigned == null || assigned.Length == 0)
            return factoryRoster;

        var assignedById = new System.Collections.Generic.Dictionary<string, GameObject>();
        foreach (GameObject prefab in assigned)
        {
            if (prefab == null) continue;
            string id = EnemyRegistry.GetJournalId(prefab);
            if (!string.IsNullOrEmpty(id))
                assignedById[id] = prefab;
        }

        var merged = new GameObject[factoryRoster.Length];
        for (int i = 0; i < factoryRoster.Length; i++)
        {
            GameObject factoryPrefab = factoryRoster[i];
            if (factoryPrefab == null)
            {
                merged[i] = null;
                continue;
            }

            string id = EnemyRegistry.GetJournalId(factoryPrefab);
            merged[i] = !string.IsNullOrEmpty(id) && assignedById.TryGetValue(id, out GameObject assetPrefab)
                ? assetPrefab
                : factoryPrefab;
        }

        return merged;
    }

    public static GameObject[] GetAllEnemyPrefabs()
    {
        return new[]
        {
            GetOrCreate("nullpointer", typeof(NullPointerEnemy), new Color(0.15f, 0.15f, 0.2f, 0.25f)),
            GetOrCreate("stackoverflow", typeof(StackOverflowEnemy), new Color(0.6f, 0.4f, 0.2f)),
            GetOrCreate("outofmemory", typeof(OutOfMemoryEnemy), new Color(0.7f, 0.2f, 0.8f)),
            GetOrCreate("concurrentmod", typeof(ConcurrentModificationEnemy), new Color(0.5f, 0.45f, 0.55f)),
            GetOrCreate("classcast", typeof(ClassCastEnemy), new Color(0.55f, 0.35f, 0.75f)),
            GetOrCreate("arrayindex", typeof(ArrayIndexOutOfBoundsEnemy), new Color(0.3f, 0.5f, 0.9f)),
            GetOrCreate("illegalstate", typeof(IllegalStateEnemy), new Color(0.4f, 0.5f, 0.45f)),
            GetOrCreate("deadlock", typeof(DeadLockEnemy), new Color(0.35f, 0.4f, 0.55f)),
            GetOrCreate("racecondition", typeof(RaceConditionEnemy), new Color(0.5f, 0.5f, 0.55f)),
            GetOrCreate("bufferoverflow", typeof(BufferOverflowEnemy), new Color(0.65f, 0.15f, 0.35f)),
            GetOrCreate("unsupportedoperation", typeof(UnsupportedOperationEnemy), new Color(0.45f, 0.4f, 0.5f)),
            GetOrCreate("securityexception", typeof(SecurityExceptionEnemy), new Color(0.55f, 0.25f, 0.2f))
        };
    }

    public static GameObject GetBossPrefab(int actIndex)
    {
        return actIndex switch
        {
            0 => GetOrCreateBoss("garbagecollector", typeof(GarbageCollectorBoss), 2.5f),
            1 => GetOrCreateBoss("jvm", typeof(JVMBoss), 3f),
            _ => GetOrCreateBoss("java", typeof(JavaBoss), 2.8f)
        };
    }

    public static GameObject CreateEnemyPrefab(string id) => GetOrCreate(id,
        id switch
        {
            "nullpointer" => typeof(NullPointerEnemy),
            "stackoverflow" => typeof(StackOverflowEnemy),
            "outofmemory" => typeof(OutOfMemoryEnemy),
            "concurrentmod" => typeof(ConcurrentModificationEnemy),
            _ => typeof(EnemyAI)
        }, Color.gray);

    private static GameObject GetOrCreate(string id, System.Type scriptType, Color color)
    {
        if (cache.TryGetValue(id, out GameObject cached) && cached != null)
            return cached;

        GameObject root = new GameObject($"{id}_EnemyPrefab");
        root.tag = "Enemy";
        root.layer = LayerMask.NameToLayer("Enemy");

        EnemyVisualBuilder.Apply(root, id, color);

        CapsuleCollider col = root.AddComponent<CapsuleCollider>();
        col.height = 2f;
        col.radius = 0.5f;
        col.center = new Vector3(0f, 1f, 0f);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.mass = 8f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        root.SetActive(false);
        root.AddComponent(scriptType);
        root.AddComponent<EnemyUnstuckController>();
        root.AddComponent<EnemyGroundSnap>();
        Object.DontDestroyOnLoad(root);
        cache[id] = root;
        return root;
    }

    private static GameObject GetOrCreateBoss(string id, System.Type scriptType, float scale)
    {
        string key = "boss_" + id;
        if (cache.TryGetValue(key, out GameObject cached) && cached != null)
            return cached;

        GameObject root = new GameObject($"{id}_BossPrefab");
        root.tag = "Enemy";
        root.layer = LayerMask.NameToLayer("Enemy");

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.transform.SetParent(root.transform, false);
        body.transform.localScale = Vector3.one * scale;
        Object.Destroy(body.GetComponent<Collider>());

        SphereCollider col = root.AddComponent<SphereCollider>();
        col.radius = scale;
        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.mass = 500f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        root.SetActive(false);
        root.AddComponent(scriptType);
        root.AddComponent<EnemyUnstuckController>();
        root.AddComponent<EnemyGroundSnap>();
        Object.DontDestroyOnLoad(root);
        cache[key] = root;
        return root;
    }
}
