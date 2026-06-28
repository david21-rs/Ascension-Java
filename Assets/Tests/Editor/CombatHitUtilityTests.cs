using NUnit.Framework;
using UnityEngine;

public class CombatHitUtilityTests
{
    [Test]
    public void IsEnemyCollider_RejectsPlayerTag()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        CapsuleCollider col = player.AddComponent<CapsuleCollider>();
        Assert.IsFalse(CombatHitUtility.IsEnemyCollider(col));
        Object.DestroyImmediate(player);
    }

    [Test]
    public void IsEnemyCollider_AcceptsEnemyTag()
    {
        GameObject enemy = new GameObject("Enemy");
        enemy.tag = "Enemy";
        CapsuleCollider col = enemy.AddComponent<CapsuleCollider>();
        Assert.IsTrue(CombatHitUtility.IsEnemyCollider(col));
        Object.DestroyImmediate(enemy);
    }

    [Test]
    public void IsEnemyCollider_AcceptsTriggerWithDamageable()
    {
        GameObject enemy = new GameObject("TriggerEnemy");
        enemy.AddComponent<NullPointerEnemy>();
        SphereCollider col = enemy.AddComponent<SphereCollider>();
        col.isTrigger = true;
        Assert.IsTrue(CombatHitUtility.IsEnemyCollider(col));
        Object.DestroyImmediate(enemy);
    }

    [Test]
    public void ResolveDamageTarget_PrefersEnemyAIOverHealth()
    {
        GameObject enemy = new GameObject("Dual");
        enemy.AddComponent<Health>();
        EnemyAI ai = enemy.AddComponent<EnemyAI>();
        CapsuleCollider col = enemy.AddComponent<CapsuleCollider>();

        IDamageable target = CombatHitUtility.ResolveDamageTarget(col);
        Assert.AreSame(ai, target);
        Object.DestroyImmediate(enemy);
    }

    [Test]
    public void ResolveDamageTarget_ReturnsCloneForCMClone()
    {
        GameObject clone = new GameObject("Clone");
        CMClone cm = clone.AddComponent<CMClone>();
        CapsuleCollider col = clone.AddComponent<CapsuleCollider>();

        Assert.AreSame(cm, CombatHitUtility.ResolveDamageTarget(col));
        Object.DestroyImmediate(clone);
    }
}
