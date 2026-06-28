using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyCombatPlayModeTests
{
    public class EnemyCase
    {
        public readonly string Id;
        public readonly System.Type Type;

        public EnemyCase(string id, System.Type type)
        {
            Id = id;
            Type = type;
        }

        public override string ToString() => Id;
    }

    static readonly EnemyCase[] Enemies =
    {
        new EnemyCase("nullpointer", typeof(NullPointerEnemy)),
        new EnemyCase("stackoverflow", typeof(StackOverflowEnemy)),
        new EnemyCase("outofmemory", typeof(OutOfMemoryEnemy)),
        new EnemyCase("concurrentmod", typeof(ConcurrentModificationEnemy)),
        new EnemyCase("classcast", typeof(ClassCastEnemy)),
        new EnemyCase("arrayindex", typeof(ArrayIndexOutOfBoundsEnemy)),
        new EnemyCase("illegalstate", typeof(IllegalStateEnemy)),
        new EnemyCase("deadlock", typeof(DeadLockEnemy)),
        new EnemyCase("racecondition", typeof(RaceConditionEnemy)),
        new EnemyCase("bufferoverflow", typeof(BufferOverflowEnemy)),
        new EnemyCase("unsupportedoperation", typeof(UnsupportedOperationEnemy)),
        new EnemyCase("securityexception", typeof(SecurityExceptionEnemy))
    };

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SyntaxRealmTestHelpers.PrepareDungeonRunState();
        SyntaxRealmTestHelpers.EnsureAudio();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);
    }

    [UnityTest]
    public IEnumerator EveryEnemy_TakeDamage_DoesNotCrash([ValueSource(nameof(Enemies))] EnemyCase entry)
    {
        GameObject enemy = SyntaxRealmTestHelpers.SpawnEnemyPrefab(entry.Id);
        Assert.IsNotNull(enemy.GetComponent(entry.Type), $"{entry.Id} missing component");

        yield return SyntaxRealmTestHelpers.WaitFrames(3);

        if (entry.Type == typeof(StackOverflowEnemy))
        {
            StackFrame[] frames = enemy.GetComponentsInChildren<StackFrame>();
            Assert.Greater(frames.Length, 0, "StackOverflow should spawn at least one frame");
            for (int i = 0; i < frames.Length; i++)
                frames[i].TakeDamage(500f);
        }
        else
        {
            IDamageable dmg = enemy.GetComponent<IDamageable>();
            Assert.IsNotNull(dmg, $"{entry.Id} should implement IDamageable");
            dmg.TakeDamage(99999f);
        }

        yield return SyntaxRealmTestHelpers.WaitFrames(5);
        Assert.Pass($"{entry.Id} damage cycle completed without crash");
    }

    [UnityTest]
    public IEnumerator ConcurrentMod_CloneDamage_DoesNotSoftLock()
    {
        GameObject enemy = SyntaxRealmTestHelpers.SpawnEnemyPrefab("concurrentmod");
        yield return SyntaxRealmTestHelpers.WaitFrames(5);

        CMClone[] clones = enemy.GetComponentsInChildren<CMClone>();
        foreach (CMClone clone in clones)
            clone.TakeDamage(99999f);

        yield return SyntaxRealmTestHelpers.WaitFrames(5);
        Assert.Pass("ConcurrentModification clone damage completed");
    }

    [UnityTest]
    public IEnumerator EnemyHealthBar_UpdatesAfterDamage()
    {
        GameObject enemy = SyntaxRealmTestHelpers.SpawnEnemyPrefab("nullpointer");
        NullPointerEnemy ai = enemy.GetComponent<NullPointerEnemy>();
        float before = ai.CurrentHealth;
        ai.TakeDamage(10f);
        yield return null;
        Assert.Less(ai.CurrentHealth, before);
    }
}
