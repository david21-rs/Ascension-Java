using UnityEngine;

// Central registry for enemy journal IDs and living-enemy checks.
public static class EnemyRegistry
{
    public static string GetJournalId(GameObject enemy)
    {
        if (enemy == null) return null;

        if (enemy.GetComponent<NullPointerEnemy>() != null) return "nullpointer";
        if (enemy.GetComponent<StackOverflowEnemy>() != null) return "stackoverflow";
        if (enemy.GetComponent<OutOfMemoryEnemy>() != null) return "outofmemory";
        if (enemy.GetComponent<ConcurrentModificationEnemy>() != null) return "concurrentmod";
        if (enemy.GetComponent<ClassCastEnemy>() != null) return "classcast";
        if (enemy.GetComponent<ArrayIndexOutOfBoundsEnemy>() != null) return "arrayindex";
        if (enemy.GetComponent<IllegalStateEnemy>() != null) return "illegalstate";
        if (enemy.GetComponent<DeadLockEnemy>() != null) return "deadlock";
        if (enemy.GetComponent<RaceConditionEnemy>() != null) return "racecondition";
        if (enemy.GetComponent<BufferOverflowEnemy>() != null) return "bufferoverflow";
        if (enemy.GetComponent<UnsupportedOperationEnemy>() != null) return "unsupportedoperation";
        if (enemy.GetComponent<SecurityExceptionEnemy>() != null) return "securityexception";
        if (enemy.GetComponent<GarbageCollectorBoss>() != null) return "boss_garbagecollector";
        if (enemy.GetComponent<JVMBoss>() != null) return "boss_jvm";
        if (enemy.GetComponent<JavaBoss>() != null) return "boss_java";

        return null;
    }

    public static bool IsJournalUnlockTarget(GameObject enemy)
    {
        if (enemy == null) return false;
        RealEnemyMarker marker = enemy.GetComponent<RealEnemyMarker>();
        if (marker != null) return marker.IsReal;
        if (enemy.GetComponent<CMClone>() != null) return false;
        return HasLivingEnemyComponent(enemy);
    }

    public static bool HasLivingEnemyComponent(GameObject obj)
    {
        if (obj == null) return false;
        return obj.GetComponent<NullPointerEnemy>() != null
            || obj.GetComponent<StackOverflowEnemy>() != null
            || obj.GetComponent<OutOfMemoryEnemy>() != null
            || obj.GetComponent<ConcurrentModificationEnemy>() != null
            || obj.GetComponent<ClassCastEnemy>() != null
            || obj.GetComponent<ArrayIndexOutOfBoundsEnemy>() != null
            || obj.GetComponent<IllegalStateEnemy>() != null
            || obj.GetComponent<DeadLockEnemy>() != null
            || obj.GetComponent<RaceConditionEnemy>() != null
            || obj.GetComponent<BufferOverflowEnemy>() != null
            || obj.GetComponent<UnsupportedOperationEnemy>() != null
            || obj.GetComponent<SecurityExceptionEnemy>() != null
            || obj.GetComponent<GarbageCollectorBoss>() != null
            || obj.GetComponent<JVMBoss>() != null
            || obj.GetComponent<JavaBoss>() != null
            || obj.GetComponent<EnemyAI>() != null;
    }

    public static bool IsEnemyAlive(GameObject obj)
    {
        if (obj == null || !obj.activeInHierarchy)
            return false;

        if (!HasLivingEnemyComponent(obj))
            return false;

        IHealthReadable health = obj.GetComponent<IHealthReadable>();
        if (health != null && health.CurrentHealth <= 0f)
            return false;

        DeadLockEnemy deadLock = obj.GetComponent<DeadLockEnemy>();
        if (deadLock != null && deadLock.IsDead)
            return false;

        ConcurrentModificationEnemy concurrent = obj.GetComponent<ConcurrentModificationEnemy>();
        if (concurrent != null && concurrent.IsDead)
            return false;

        return true;
    }

    public static string GetQuizIdForCodex(string codexId)
    {
        return codexId switch
        {
            "nullpointer" => "quiz_nullpointer",
            "stackoverflow" => "quiz_stackoverflow",
            "outofmemory" => "quiz_outofmemory",
            "concurrentmod" => "quiz_concurrentmod",
            "classcast" => "quiz_classcast",
            "arrayindex" => "quiz_arrayindex",
            "illegalstate" => "quiz_illegalstate",
            "deadlock" => "quiz_deadlock",
            "racecondition" => "quiz_racecondition",
            "bufferoverflow" => "quiz_bufferoverflow",
            "unsupportedoperation" => "quiz_unsupportedoperation",
            "securityexception" => "quiz_securityexception",
            _ => null
        };
    }
}

// Marks the real copy among illusion enemies. Only real copies unlock the journal.
public class RealEnemyMarker : MonoBehaviour
{
    public bool IsReal = true;
}
