using UnityEngine;
using System.Collections;

public class JVMBoss : BossBase
{
    private readonly float[] phaseThresholds = { 0.75f, 0.4f };
    private float adaptiveTimer = 5f;
    private string adaptiveStrategy = "range";
    private Renderer ringRenderer;
    private Color phaseColor = new Color(0.3f, 0.5f, 1f);

    protected override void Awake()
    {
        base.Awake();
        bossName = "The JVM";
        journalId = "boss_jvm";
        maxHealth = EnemyConfig.JVMMaxHp;
        BuildVisuals();
    }

    private void BuildVisuals()
    {
        transform.localScale = Vector3.one * 2.2f;
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.transform.SetParent(transform, false);
        ring.transform.localScale = new Vector3(2f, 0.05f, 2f);
        Object.Destroy(ring.GetComponent<Collider>());
        ringRenderer = ring.GetComponent<Renderer>();
        ringRenderer.material.color = phaseColor;
    }

    void Update()
    {
        if (isDead) return;
        CheckPhaseThresholds(phaseThresholds);
        adaptiveTimer -= Time.deltaTime;
        if (adaptiveTimer <= 0f)
        {
            adaptiveTimer = 5f;
            CycleAdaptiveStrategy();
        }
        if (ringRenderer != null) ringRenderer.material.color = phaseColor;
    }

    private void CycleAdaptiveStrategy()
    {
        if (player == null) return;
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > 8f) adaptiveStrategy = "range";
        else if (PlayerMovementExtensions.FindMovementSpeed(player) < 2f) adaptiveStrategy = "melee";
        else adaptiveStrategy = "aoe";
        phaseColor = adaptiveStrategy switch
        {
            "range" => Color.cyan,
            "melee" => Color.red,
            _ => Color.yellow
        };
    }

    protected override string GetPhaseName() => currentPhase switch
    {
        1 => "Interpreted Mode",
        2 => "JIT Compilation",
        _ => "Fully Optimized"
    };

    protected override void OnRoomEnter() => ShowVoice("Initializing runtime environment. Loading your failure.");
    protected override void OnPhaseTransition(int newPhase)
    {
        if (newPhase == 2)
        {
            phaseColor = Color.yellow;
            ShowVoice("Hot spots detected. Compiling optimal counter-strategies.");
        }
        else if (newPhase == 3)
        {
            phaseColor = Color.red;
            ShowVoice("Native compilation complete. You cannot optimize around this.");
        }
    }
    protected override void OnBossDeath() => ShowVoice("Runtime terminated. Gracefully.");
    protected override void OnPlayerDeathVoice() => ShowVoice("Exception caught. Stack trace cleared.");

    protected override IEnumerator RunPhaseAttacks()
    {
        if (currentPhase == 1)
        {
            yield return BytecodeExecution();
            yield return ClassLoading();
            yield return ExceptionHandling();
        }
        else if (currentPhase == 2)
        {
            yield return JustInTimeCompilation();
            yield return OptimizationPass();
            yield return GarbageCollectionPause();
        }
        else
        {
            yield return AdaptiveOptimization();
            yield return StackHeapAssault();
            if (currentHealth / maxHealth < 0.15f)
                yield return SystemExit();
        }
    }

    private IEnumerator BytecodeExecution()
    {
        string[] ops = { "PROJECTILE", "DASH", "AOE" };
        foreach (string op in ops)
        {
            CombatTextManager.ShowAttackName(transform.position, op);
            yield return ExecuteOp(op);
            yield return new WaitForSeconds(2f);
        }
    }

    private IEnumerator ExecuteOp(string op)
    {
        if (player == null) yield break;
        switch (op)
        {
            case "PROJECTILE":
                Vector3 dir = FlatToPlayer();
                CombatProjectileUtility.SpawnEnemyProjectile(
                    transform.position + Vector3.up, dir, 18f, Color.cyan);
                break;
            case "DASH":
                transform.position += FlatToPlayer() * 6f;
                break;
            default:
                Collider[] hits = Physics.OverlapSphere(transform.position, 5f);
                foreach (Collider h in hits)
                    if (h.CompareTag("Player")) h.GetComponent<IDamageable>()?.TakeDamage(22f);
                break;
        }
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator ClassLoading()
    {
        CombatTextManager.ShowAttackName(transform.position, "LOADING CLASS...");
        yield return new WaitForSeconds(3f);
        GameObject mini = EnemyPrefabFactory.CreateEnemyPrefab("nullpointer");
        if (mini != null)
        {
            GameObject spawned = Instantiate(mini, transform.position + Vector3.right * 4f, Quaternion.identity);
            spawned.transform.localScale = Vector3.one * 1.5f;
            spawned.SetActive(true);

            RoomEnemyLink link = GetComponent<RoomEnemyLink>();
            if (link != null && link.OwnerRoom != null)
                link.OwnerRoom.RegisterEnemy(spawned);
        }
        yield return new WaitForSeconds(8f);
    }

    private IEnumerator ExceptionHandling()
    {
        if (player == null) yield break;
        GameObject tryProj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        tryProj.transform.position = transform.position;
        tryProj.GetComponent<Renderer>().material.color = Color.green;
        CombatProjectileUtility.StripBlockingCollider(tryProj);
        Vector3 dir = (player.position - transform.position).normalized;
        Rigidbody rb = tryProj.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = dir * 10f;
        yield return new WaitForSeconds(2f);
        if (Vector3.Distance(tryProj.transform.position, player.position) < 2f)
            player.GetComponent<IDamageable>()?.TakeDamage(30f);
        else
        {
            Collider[] hits = Physics.OverlapSphere(tryProj.transform.position, 4f);
            foreach (Collider h in hits)
                if (h.CompareTag("Player")) h.GetComponent<IDamageable>()?.TakeDamage(20f);
        }
        Destroy(tryProj);
    }

    private IEnumerator JustInTimeCompilation()
    {
        string weapon = PlayerWeaponTracker.LastUsedWeaponId;
        ShowVoice("Your pattern is now mine. More efficient.");
        CombatTextManager.ShowAttackName(transform.position, $"COMPILING: {weapon}");
        yield return new WaitForSeconds(4f);
        for (int i = 0; i < 5; i++)
        {
            yield return ExecuteOp(PlayerWeaponTracker.GetLastAttackStyle() == WeaponAttackStyle.Ranged ? "PROJECTILE" : "DASH");
            yield return new WaitForSeconds(2f);
        }
    }

    private IEnumerator OptimizationPass()
    {
        for (int i = 0; i < 8; i++)
        {
            yield return ExecuteOp("AOE");
            yield return new WaitForSeconds(0.5f);
        }
        yield return new WaitForSeconds(4f);
    }

    private IEnumerator GarbageCollectionPause()
    {
        GameplayStateManager.Instance?.SetWorldPaused(true);
        yield return new WaitForSecondsRealtime(4f);
        GameplayStateManager.Instance?.ClearWorldPause();
        if (player != null) player.GetComponent<IDamageable>()?.TakeDamage(25f);
    }

    private IEnumerator AdaptiveOptimization()
    {
        yield return ExecuteOp(adaptiveStrategy == "range" ? "PROJECTILE" : adaptiveStrategy == "melee" ? "DASH" : "AOE");
        yield return new WaitForSeconds(2f);
    }

    private IEnumerator StackHeapAssault()
    {
        CombatTextManager.ShowAttackName(transform.position, "STACK | HEAP");
        for (int i = 0; i < 10; i++)
        {
            yield return ExecuteOp(i % 2 == 0 ? "DASH" : "AOE");
            yield return new WaitForSeconds(1f);
        }
    }

    private IEnumerator SystemExit()
    {
        CombatTextManager.ShowAttackName(transform.position, "TERMINATING PROGRAM...");
        int[] weakCounts = { 8, 6, 4, 2 };
        int hits = 0;
        for (int c = 10; c >= 0; c--)
        {
            CombatTextManager.ShowAttackName(transform.position, c.ToString());
            foreach (int wc in weakCounts)
            {
                if (c == wc)
                {
                    yield return new WaitForSeconds(EnemyConfig.JVMWeakPointWindow);
                    // Close-range hit check during the vulnerability window.
                    if (player != null && Vector3.Distance(transform.position, player.position) < 4f)
                        hits++;
                }
            }
            yield return new WaitForSeconds(1f);
        }
        if (hits < 1 && player != null)
            player.GetComponent<IDamageable>()?.TakeDamage(999f);
    }
}

public static class PlayerMovementExtensions
{
    public static float FindMovementSpeed(Transform player)
    {
        PlayerMovement m = player.GetComponent<PlayerMovement>();
        return m != null ? m.GetCurrentSpeed() : 0f;
    }
}
