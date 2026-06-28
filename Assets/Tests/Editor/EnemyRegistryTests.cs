using NUnit.Framework;
using UnityEngine;

public class EnemyRegistryTests
{
    [Test]
    public void GetJournalId_ReturnsExpectedId_ForEachEnemyType()
    {
        AssertJournalId<NullPointerEnemy>("nullpointer");
        AssertJournalId<StackOverflowEnemy>("stackoverflow");
        AssertJournalId<OutOfMemoryEnemy>("outofmemory");
        AssertJournalId<ConcurrentModificationEnemy>("concurrentmod");
        AssertJournalId<ClassCastEnemy>("classcast");
        AssertJournalId<ArrayIndexOutOfBoundsEnemy>("arrayindex");
        AssertJournalId<IllegalStateEnemy>("illegalstate");
        AssertJournalId<DeadLockEnemy>("deadlock");
        AssertJournalId<RaceConditionEnemy>("racecondition");
        AssertJournalId<BufferOverflowEnemy>("bufferoverflow");
        AssertJournalId<UnsupportedOperationEnemy>("unsupportedoperation");
        AssertJournalId<SecurityExceptionEnemy>("securityexception");
        AssertJournalId<GarbageCollectorBoss>("boss_garbagecollector");
        AssertJournalId<JVMBoss>("boss_jvm");
        AssertJournalId<JavaBoss>("boss_java");
    }

    [Test]
    public void IsJournalUnlockTarget_RejectsClones()
    {
        GameObject clone = new GameObject("Clone");
        clone.AddComponent<CMClone>();
        Assert.IsFalse(EnemyRegistry.IsJournalUnlockTarget(clone));
        Object.DestroyImmediate(clone);
    }

    [Test]
    public void IsJournalUnlockTarget_AcceptsRealEnemyMarker()
    {
        GameObject enemy = new GameObject("Real");
        enemy.AddComponent<NullPointerEnemy>();
        RealEnemyMarker marker = enemy.AddComponent<RealEnemyMarker>();
        marker.IsReal = true;
        Assert.IsTrue(EnemyRegistry.IsJournalUnlockTarget(enemy));
        Object.DestroyImmediate(enemy);
    }

    [Test]
    public void HasLivingEnemyComponent_DetectsGenericEnemyAI()
    {
        GameObject go = new GameObject("Generic");
        go.AddComponent<EnemyAI>();
        Assert.IsTrue(EnemyRegistry.HasLivingEnemyComponent(go));
        Object.DestroyImmediate(go);
    }

    static void AssertJournalId<T>(string expected) where T : Component
    {
        GameObject go = new GameObject(typeof(T).Name);
        go.AddComponent<T>();
        Assert.AreEqual(expected, EnemyRegistry.GetJournalId(go));
        Object.DestroyImmediate(go);
    }
}
