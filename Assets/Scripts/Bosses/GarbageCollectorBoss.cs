// Boss fight themed on garbage collection with debris and pillar phases.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GarbageCollectorBoss : BossBase
{
    private readonly float[] phaseThresholds = { 0.66f, 0.33f };
    private readonly List<GameObject> debris = new List<GameObject>();
    private readonly Dictionary<GameObject, int> pillarNumbers = new Dictionary<GameObject, int>();
    private Renderer coreRenderer;
    private Color coreGreen = new Color(0.2f, 0.9f, 0.3f);
    private Color coreRed = new Color(0.95f, 0.2f, 0.15f);

    protected override void Awake()
    {
        base.Awake();
        bossName = "The Garbage Collector";
        journalId = "boss_garbagecollector";
        maxHealth = EnemyConfig.GarbageCollectorMaxHp;
        BuildVisuals();
    }

    private void BuildVisuals()
    {
        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.transform.SetParent(transform, false);
        core.transform.localScale = Vector3.one * 2f;
        Object.Destroy(core.GetComponent<Collider>());
        coreRenderer = core.GetComponent<Renderer>();
        coreRenderer.material.color = coreGreen;

        for (int i = 0; i < 10; i++)
        {
            GameObject d = GameObject.CreatePrimitive(PrimitiveType.Cube);
            d.transform.SetParent(transform, false);
            d.transform.localScale = Vector3.one * Random.Range(0.2f, 0.5f);
            d.transform.localPosition = Random.insideUnitSphere * 2.5f;
            Object.Destroy(d.GetComponent<Collider>());
            debris.Add(d);
        }
    }

    void Update()
    {
        if (isDead) return;
        float pct = currentHealth / maxHealth;
        if (coreRenderer != null)
            coreRenderer.material.color = Color.Lerp(coreRed, coreGreen, pct / 0.33f);
        foreach (GameObject d in debris)
        {
            if (d == null) continue;
            d.transform.RotateAround(transform.position, Vector3.up, Time.deltaTime * (30f + d.GetInstanceID() % 20));
        }
        CheckPhaseThresholds(phaseThresholds);
    }

    protected override string GetPhaseName() => currentPhase switch
    {
        1 => "Minor Collection",
        2 => "Major Collection",
        _ => "Full GC"
    };

    protected override void OnRoomEnter() => ShowVoice("Allocating memory for your defeat.");

    protected override void OnPhaseTransition(int newPhase)
    {
        if (newPhase == 2) ShowVoice("INITIATING MAJOR GC. All references will be cleared.");
        else if (newPhase == 3) ShowVoice("CRITICAL MEMORY STATE. Purging everything.");
    }

    protected override void OnBossDeath()
    {
        ShowVoice("Memory... reclaimed.");
        CleanupHazards();
    }

    private void CleanupHazards()
    {
        foreach (WeakReferenceAdd wra in Object.FindObjectsByType<WeakReferenceAdd>(FindObjectsSortMode.None))
        {
            if (wra != null)
                Object.Destroy(wra.gameObject);
        }

        foreach (MemoryLeakOrb mlo in Object.FindObjectsByType<MemoryLeakOrb>(FindObjectsSortMode.None))
        {
            if (mlo != null)
                Object.Destroy(mlo.gameObject);
        }
    }
    protected override void OnPlayerDeathVoice() => ShowVoice("Object reference lost. Cleaning up.");

    protected override IEnumerator RunPhaseAttacks()
    {
        switch (currentPhase)
        {
            case 1:
                yield return MarkAndSweep();
                yield return MemoryPressure();
                yield return ReferenceCleanup();
                break;
            case 2:
                yield return StopTheWorld();
                yield return HeapDefragmentation();
                yield return MemoryLeakPunishment();
                break;
            default:
                yield return ConcurrentCollection();
                if (currentHealth / maxHealth < 0.1f)
                    yield return OutOfMemoryDesperation();
                break;
        }
    }

    private IEnumerator MarkAndSweep()
    {
        CombatTextManager.ShowAttackName(transform.position, "MARKING...");
        yield return new WaitForSeconds(3f);
        Vector3 dashDir = FlatToPlayer();
        for (float t = 0f; t < 2f; t += Time.deltaTime)
        {
            if (GameplayStateManager.CanBossSimulate())
                CharacterMovementHelper.MoveTowardsWithCollision(transform, rb, transform.position + dashDir * 16f, 8f);
            yield return null;
        }
        if (player != null && Vector3.Distance(transform.position, player.position) < 4f)
            player.GetComponent<IDamageable>()?.TakeDamage(25f);
    }

    private IEnumerator MemoryPressure()
    {
        yield return new WaitForSeconds(2f);
        for (float t = 0f; t < 8f; t += Time.deltaTime)
        {
            if (player != null && Vector3.Distance(transform.position, player.position) > 8f - t)
                player.GetComponent<IDamageable>()?.TakeDamage(3f * Time.deltaTime);
            yield return null;
        }
        yield return new WaitForSeconds(3f);
    }

    private IEnumerator ReferenceCleanup()
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject refObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            refObj.transform.position = transform.position + Random.insideUnitSphere * 3f;
            refObj.transform.localScale = Vector3.one * 0.4f;
            CombatProjectileUtility.StripBlockingCollider(refObj);
            refObj.AddComponent<WeakReferenceAdd>().Init(player, 8f);
            yield return new WaitForSeconds(0.3f);
        }
        yield return new WaitForSeconds(4f);
    }

    private IEnumerator StopTheWorld()
    {
        CombatTextManager.ShowAttackName(transform.position, "PAUSING...");
        GameplayStateManager.Instance?.SetWorldPaused(true);
        yield return new WaitForSecondsRealtime(2f);
        Vector3 chargeTarget = player != null ? player.position : transform.position;
        for (float t = 0f; t < 4f; t += Time.unscaledDeltaTime)
        {
            CharacterMovementHelper.MoveTowardsWithCollision(transform, rb, chargeTarget, 6f);
            yield return null;
        }
        GameplayStateManager.Instance?.ClearWorldPause();
        Collider[] hits = Physics.OverlapSphere(transform.position, 5f);
        foreach (Collider h in hits)
            if (h.CompareTag("Player")) h.GetComponent<IDamageable>()?.TakeDamage(40f);
    }

    private IEnumerator HeapDefragmentation()
    {
        pillarNumbers.Clear();
        RoomEnemyLink link = GetComponent<RoomEnemyLink>();
        Room room = link != null ? link.OwnerRoom : null;
        List<Vector3> pillars = new List<Vector3>();
        if (room != null)
        {
            for (int i = 0; i < 4; i++)
                pillars.Add(room.transform.position + new Vector3((i - 1.5f) * 5f, 0f, 5f));
        }
        else
        {
            for (int i = 0; i < 4; i++)
                pillars.Add(transform.position + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * 8f);
        }

        for (int i = 0; i < pillars.Count; i++)
        {
            CombatTextManager.ShowAttackName(pillars[i], $"#{i + 1}");
            while (Vector3.Distance(transform.position, pillars[i]) > 1f)
            {
                CharacterMovementHelper.MoveTowardsWithCollision(transform, rb, pillars[i], 12f);
                yield return null;
            }
            Collider[] hits = Physics.OverlapSphere(pillars[i], 3f);
            foreach (Collider h in hits)
                if (h.CompareTag("Player")) h.GetComponent<IDamageable>()?.TakeDamage(20f);
        }
    }

    private IEnumerator MemoryLeakPunishment()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.transform.position = transform.position + Random.insideUnitSphere * 4f;
            orb.GetComponent<Renderer>().material.color = new Color(0.7f, 0.2f, 0.8f);
            CombatProjectileUtility.StripBlockingCollider(orb);
            orb.AddComponent<MemoryLeakOrb>();
            yield return new WaitForSeconds(0.5f);
        }
        yield return new WaitForSeconds(12f);
    }

    private IEnumerator ConcurrentCollection()
    {
        yield return MarkAndSweep();
        yield return MemoryPressure();
        yield return ReferenceCleanup();
    }

    private IEnumerator OutOfMemoryDesperation()
    {
        CombatTextManager.ShowAttackName(transform.position, "CRITICAL: OUT OF MEMORY");
        float elapsed = 0f;
        while (elapsed < 20f && !isDead)
        {
            elapsed += Time.deltaTime;
            if (player != null)
            {
                float fill = elapsed / 20f;
                if (fill > 0.95f) player.GetComponent<IDamageable>()?.TakeDamage(999f);
            }
            yield return null;
        }
    }
}

public class WeakReferenceAdd : MonoBehaviour
{
    private Transform target;
    private float dps;

    public void Init(Transform playerTarget, float damagePerSecond)
    {
        target = playerTarget;
        dps = damagePerSecond;
        Destroy(gameObject, 8f);
    }

    void Update()
    {
        if (target == null) return;
        transform.position = Vector3.MoveTowards(transform.position, target.position, 3f * Time.deltaTime);
        if (Vector3.Distance(transform.position, target.position) < 1f)
            target.GetComponent<IDamageable>()?.TakeDamage(dps * Time.deltaTime);
    }
}

public class MemoryLeakOrb : MonoBehaviour
{
    private float scale = 1f;
    void Update()
    {
        scale += 0.05f * Time.deltaTime;
        transform.localScale = Vector3.one * scale;
        if (scale > 3f)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, 4f);
            foreach (Collider h in hits)
                if (h.CompareTag("Player")) h.GetComponent<IDamageable>()?.TakeDamage(50f);
            Destroy(gameObject);
        }
    }
}
