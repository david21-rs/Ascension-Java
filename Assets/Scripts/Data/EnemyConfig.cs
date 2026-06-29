// Tunable enemy and boss constants. Keep gameplay numbers here, not in logic classes.
public static class EnemyConfig
{
    public const int EnemiesPerAct = 4;
    public const int TotalActs = 3;
    public const int TotalCombatRooms = 24;

    // NullPointer
    public const float NullPointerOpacity = 0.25f;
    public const float NullPointerStunDuration = 2f;
    public const float NullPointerSplitScale = 0.4f;
    public const int NullPointerSplitCount = 2;

    // StackOverflow
    public const int StackOverflowMaxDepth = 8;
    public const float StackOverflowFrameScaleRatio = 0.8f;
    public const float StackOverflowGrowthInterval = 3f;
    public const float StackOverflowWobbleDuration = 1f;

    // OutOfMemory
    public const float OutOfMemoryGrowthInterval = 2f;
    public const float OutOfMemoryGrowthPercent = 0.1f;
    public const float OutOfMemoryMaxScale = 3f;
    public const float OutOfMemoryCrackScaleThreshold = 2f;

    // ConcurrentModification
    public const int ConcurrentModificationCloneCount = 3;
    public const float ConcurrentModificationShuffleInvuln = 0.3f;

    // ClassCast
    public const float ClassCastFrenzyHpThreshold = 0.3f;
    public const float ClassCastCorruptionInterval = 8f;
    public const float ClassCastCorruptionDuration = 5f;

    // ArrayIndexOutOfBounds
    public const int ArrayIndexSegmentCount = 4;
    public const float ArrayIndexChargeSpeedMult = 3f;
    public const float ArrayIndexWallStunDuration = 2f;

    // IllegalState
    public const float IllegalStateCorruptionChance = 0.3f;
    public const float IllegalStateTransitionDuration = 1f;
    public const float IllegalStateHealPercent = 0.2f;

    // DeadLock
    public const float DeadLockRespawnWindow = 3f;
    public const float DeadLockRespawnHpPercent = 0.5f;
    public const float DeadLockOrbitRadius = 2.5f;
    public const float DeadLockOrbitSpeed = 0.65f;
    public const float DeadLockMoveSpeed = 3.5f;

    // RaceCondition
    public const float RaceConditionSpeedChangeInterval = 0.5f;
    public const float RaceConditionHitboxDelay = 0.5f;
    public const float RaceConditionSlowFieldMultiplier = 0.5f;

    // BufferOverflow
    public const float BufferOverflowTrailInterval = 0.2f;
    public const float BufferOverflowTrailLifetime = 10f;
    public const float BufferOverflowCriticalFillDuration = 20f;

    // UnsupportedOperation
    public const float UnsupportedOperationRotateInterval = 5f;
    public const float UnsupportedOperationRejectionHpThreshold = 0.3f;

    // SecurityException
    public const int SecurityExceptionMaxTokens = 3;
    public const float SecurityExceptionAuthDuration = 5f;
    public const float SecurityExceptionTokenSpawnInterval = 6f;
    public const float SecurityExceptionAdminTokenInterval = 4f;
    public const float SecurityExceptionAdminHpThreshold = 0.25f;

    // Boss HP
    public const float GarbageCollectorMaxHp = 3000f;
    public const float JVMMaxHp = 5000f;
    public const float JavaBossMaxHp = 8000f;

    // Java Phase 4
    public const float JavaPhase4AttackMinDuration = 3f;
    public const float JavaPhase4AttackMaxDuration = 5f;
    public const float JavaGoodbyeHpThreshold = 0.05f;

    // JVM System.exit weak points
    public const float JVMWeakPointWindow = 0.8f;

    // Reserved for elite rooms: InterruptedException, ParseException, TimeoutException.
}
