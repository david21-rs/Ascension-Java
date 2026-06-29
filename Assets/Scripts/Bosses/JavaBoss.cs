// Multi-phase Java language boss with escalating mechanic attacks.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class JavaBoss : BossBase
{
    private readonly float[] phaseThresholds = { 0.75f, 0.4f, 0.2f };
    private static readonly string[] Phase4AttackOrder =
    {
        "AnonymousInnerClass", "CheckedException", "StreamProcessing", "PatternMatching",
        "RecordPattern", "SealedClasses", "SwitchExpression", "ThreadSwarm", "StructuredConcurrency"
    };
    private bool goodbyeTriggered;
    private Renderer bodyRenderer;

    protected override void Awake()
    {
        base.Awake();
        bossName = "Java";
        journalId = "boss_java";
        maxHealth = EnemyConfig.JavaBossMaxHp;
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(transform, false);
        body.transform.localScale = new Vector3(1.2f, 2f, 1.2f);
        Object.Destroy(body.GetComponent<Collider>());
        bodyRenderer = body.GetComponent<Renderer>();
        bodyRenderer.material.color = new Color(0.9f, 0.85f, 0.7f);
    }

    void Update()
    {
        if (isDead) return;
        CheckPhaseThresholds(phaseThresholds);
        if (!goodbyeTriggered && currentHealth / maxHealth < EnemyConfig.JavaGoodbyeHpThreshold)
            StartCoroutine(SystemOutGoodbye());
    }

    protected override string GetPhaseName() => currentPhase switch
    {
        1 => "Java 8",
        2 => "Java 17",
        3 => "Java 21",
        _ => "Java Evolved"
    };

    protected override void OnRoomEnter() => ShowVoice("Every program has a runtime. Yours ends here.");
    protected override void OnPhaseTransition(int newPhase)
    {
        switch (newPhase)
        {
            case 1: ShowVoice("Let us begin with the classics."); break;
            case 2: ShowVoice("Legacy is comfortable. But progress is inevitable."); break;
            case 3: ShowVoice("Concurrency is the future. Handle it."); break;
            case 4: ShowVoice("This is everything I have ever been. And will ever be."); break;
        }
    }
    protected override void OnBossDeath() => ShowVoice("Runtime complete. Zero errors. Zero warnings.");
    protected override void OnPlayerDeathVoice() => ShowVoice("Unhandled exception. Program terminated.");

    protected override IEnumerator RunPhaseAttacks()
    {
        switch (currentPhase)
        {
            case 1:
                yield return AnonymousInnerClass();
                yield return CheckedException();
                yield return VerboseSyntax();
                yield return StreamProcessing();
                break;
            case 2:
                yield return PatternMatching();
                yield return RecordPattern();
                yield return SealedClasses();
                yield return SwitchExpression();
                break;
            case 3:
                yield return ThreadSwarm();
                yield return StructuredConcurrency();
                break;
            default:
                yield return FullStackExecution();
                break;
        }
    }

    private IEnumerator AnonymousInnerClass()
    {
        List<GameObject> clones = new List<GameObject>();
        for (int i = 0; i < 4; i++)
        {
            GameObject c = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            c.transform.position = transform.position + Random.insideUnitSphere * 6f;
            c.transform.localScale = transform.localScale;
            CombatProjectileUtility.StripBlockingCollider(c);
            clones.Add(c);
        }
        yield return new WaitForSeconds(EnemyConfig.JavaPhase4AttackMinDuration);
        foreach (GameObject c in clones) Destroy(c);
    }

    private IEnumerator CheckedException()
    {
        if (player == null) yield break;
        for (int i = 0; i < 8; i++)
        {
            GameObject ex = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ex.transform.position = player.position + Random.insideUnitSphere * 4f;
            ex.transform.localScale = Vector3.one * 0.5f;
            ex.GetComponent<Renderer>().material.color = Color.red;
            CombatProjectileUtility.StripBlockingCollider(ex);
            Destroy(ex, 20f);
        }
        yield return new WaitForSeconds(EnemyConfig.JavaPhase4AttackMaxDuration);
    }

    private IEnumerator VerboseSyntax()
    {
        CombatTextManager.ShowAttackName(transform.position, "COMPILING...");
        yield return new WaitForSeconds(4f);
        Collider[] hits = Physics.OverlapSphere(transform.position, 12f);
        foreach (Collider h in hits)
            if (h.CompareTag("Player")) h.GetComponent<IDamageable>()?.TakeDamage(45f);
    }

    private IEnumerator StreamProcessing()
    {
        for (int phase = 0; phase < 3; phase++)
        {
            CombatTextManager.ShowAttackName(transform.position, new[] { "Filter", "Map", "Collect" }[phase]);
            yield return new WaitForSeconds(EnemyConfig.JavaPhase4AttackMinDuration);
        }
    }

    private IEnumerator PatternMatching() { yield return ExecuteReactiveAttack(); }
    private IEnumerator RecordPattern() { yield return ExecuteReactiveAttack(); }
    private IEnumerator SealedClasses() { yield return ExecuteReactiveAttack(); }
    private IEnumerator SwitchExpression() { yield return ExecuteReactiveAttack(); }

    private IEnumerator ExecuteReactiveAttack()
    {
        if (player == null) yield break;
        transform.position = Vector3.MoveTowards(transform.position, player.position, 10f * EnemyConfig.JavaPhase4AttackMinDuration);
        player.GetComponent<IDamageable>()?.TakeDamage(20f);
        yield return new WaitForSeconds(EnemyConfig.JavaPhase4AttackMinDuration);
    }

    private IEnumerator ThreadSwarm()
    {
        for (int i = 0; i < 20; i++)
        {
            GameObject t = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            t.transform.position = transform.position + Random.insideUnitSphere * 8f;
            t.transform.localScale = Vector3.one * 0.3f;
            CombatProjectileUtility.StripBlockingCollider(t);
            Object.Destroy(t, 2f);
            if (player != null && Vector3.Distance(t.transform.position, player.position) < 1f)
                player.GetComponent<IDamageable>()?.TakeDamage(5f);
        }
        yield return new WaitForSeconds(EnemyConfig.JavaPhase4AttackMaxDuration);
    }

    private IEnumerator StructuredConcurrency()
    {
        for (int p = 0; p < 3; p++)
        {
            for (int c = 0; c < 5; c++)
            {
                GameObject child = GameObject.CreatePrimitive(PrimitiveType.Cube);
                child.transform.position = transform.position + Random.insideUnitSphere * 5f;
                child.transform.localScale = Vector3.one * 0.4f;
                CombatProjectileUtility.StripBlockingCollider(child);
                Destroy(child, 4f);
            }
            yield return new WaitForSeconds(EnemyConfig.JavaPhase4AttackMinDuration);
        }
    }

    private IEnumerator FullStackExecution()
    {
        foreach (string attack in Phase4AttackOrder)
        {
            bodyRenderer.material.color = Random.ColorHSV();
            yield return new WaitForSeconds(0.5f);
            CombatTextManager.ShowAttackName(transform.position, attack);
            switch (attack)
            {
                case "AnonymousInnerClass": yield return AnonymousInnerClass(); break;
                case "CheckedException": yield return CheckedException(); break;
                case "StreamProcessing": yield return StreamProcessing(); break;
                case "ThreadSwarm": yield return ThreadSwarm(); break;
                case "StructuredConcurrency": yield return StructuredConcurrency(); break;
                default: yield return ExecuteReactiveAttack(); break;
            }
        }
    }

    private IEnumerator SystemOutGoodbye()
    {
        if (goodbyeTriggered) yield break;
        goodbyeTriggered = true;
        ShowVoice("This program will now terminate.");
        for (int c = 10; c >= 0; c--)
        {
            CombatTextManager.ShowAttackName(transform.position, c.ToString());
            if (c == 5) SpawnClosingWalls();
            if (c == 3 && player != null) player.GetComponent<IDamageable>()?.TakeDamage(10f);
            yield return new WaitForSeconds(1f);
        }
        if (player != null) player.GetComponent<IDamageable>()?.TakeDamage(80f);
    }

    private void SpawnClosingWalls()
    {
        RoomEnemyLink link = GetComponent<RoomEnemyLink>();
        Vector3 center = link != null && link.OwnerRoom != null ? link.OwnerRoom.transform.position : transform.position;
        for (int i = 0; i < 8; i++)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            float angle = i * 45f * Mathf.Deg2Rad;
            wall.transform.position = center + new Vector3(Mathf.Cos(angle), 1f, Mathf.Sin(angle)) * 14f;
            wall.transform.localScale = new Vector3(3f, 3f, 1f);
            CombatProjectileUtility.StripBlockingCollider(wall);
            ClosingWall closer = wall.AddComponent<ClosingWall>();
            closer.Init(center);
            Destroy(wall, 18f);
        }
    }
}

public class ClosingWall : MonoBehaviour
{
    private Vector3 target;
    public void Init(Vector3 center) => target = center;

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, 2f * Time.deltaTime);
    }
}
