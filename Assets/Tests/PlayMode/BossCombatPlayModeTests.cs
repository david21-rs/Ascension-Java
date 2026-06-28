using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BossCombatPlayModeTests
{
    public class BossCase
    {
        public readonly int Act;
        public readonly System.Type Type;
        public readonly string JournalId;

        public BossCase(int act, System.Type type, string journalId)
        {
            Act = act;
            Type = type;
            JournalId = journalId;
        }

        public override string ToString() => JournalId;
    }

    static readonly BossCase[] Bosses =
    {
        new BossCase(0, typeof(GarbageCollectorBoss), "boss_garbagecollector"),
        new BossCase(1, typeof(JVMBoss), "boss_jvm"),
        new BossCase(2, typeof(JavaBoss), "boss_java")
    };

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SyntaxRealmTestHelpers.PrepareDungeonRunState();
        SyntaxRealmTestHelpers.EnsureAudio();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);
    }

    [UnityTest]
    public IEnumerator EveryBoss_TakeDamageAndPhaseTransition_DoesNotSoftLock([ValueSource(nameof(Bosses))] BossCase entry)
    {
        GameObject bossObj = SyntaxRealmTestHelpers.SpawnBossPrefab(entry.Act);
        BossBase boss = bossObj.GetComponent(entry.Type) as BossBase;
        Assert.IsNotNull(boss, $"{entry.JournalId} missing BossBase component");

        yield return SyntaxRealmTestHelpers.WaitFrames(3);

        float chunk = boss.MaxHealth * 0.35f;
        for (int i = 0; i < 4; i++)
        {
            boss.TakeDamage(chunk);
            yield return SyntaxRealmTestHelpers.WaitFrames(2);
        }

        Assert.IsTrue(boss.CurrentPhase >= 1, "Boss should remain in a valid phase");
        Assert.Pass($"{entry.JournalId} phase damage cycle completed");
    }

    [UnityTest]
    public IEnumerator Boss_Death_DoesNotLeaveTransitioningForever()
    {
        GameObject bossObj = SyntaxRealmTestHelpers.SpawnBossPrefab(0);
        GarbageCollectorBoss boss = bossObj.GetComponent<GarbageCollectorBoss>();
        yield return SyntaxRealmTestHelpers.WaitFrames(2);

        boss.TakeDamage(boss.MaxHealth * 2f);
        yield return SyntaxRealmTestHelpers.WaitFrames(10);

        Assert.IsFalse(boss.IsTransitioning, "Boss should not stay transitioning after death");
    }

    [UnityTest]
    public IEnumerator Boss_HealthBarReflectsDamage()
    {
        GameObject bossObj = SyntaxRealmTestHelpers.SpawnBossPrefab(1);
        JVMBoss boss = bossObj.GetComponent<JVMBoss>();
        yield return SyntaxRealmTestHelpers.WaitFrames(2);

        float before = boss.CurrentHealth;
        boss.TakeDamage(50f);
        boss.ResyncHealthBar();
        yield return null;

        Assert.Less(boss.CurrentHealth, before);
        Assert.AreEqual(boss.CurrentHealth / boss.MaxHealth, boss.HealthPercent, 0.01f);
    }
}
