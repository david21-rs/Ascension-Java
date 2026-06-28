using UnityEngine;

public static class RunBuffTracker
{
    // Formula: finalDamage = baseDamage * DamageMultiplier; boosts add to multiplier (e.g. +0.1 = 10%).
    public static float DamageMultiplier { get; private set; } = 1f;
    public static float SpeedMultiplier { get; private set; } = 1f;
    public static float CooldownMultiplier { get; private set; } = 1f;

    public static void Reset()
    {
        DamageMultiplier = 1f;
        SpeedMultiplier = 1f;
        CooldownMultiplier = 1f;
    }

    public static void AddDamageBoost(float percent)
    {
        DamageMultiplier += percent;
    }

    public static void AddSpeedBoost(float percent)
    {
        SpeedMultiplier += percent;
    }

    public static void AddCooldownReduction(float percent)
    {
        CooldownMultiplier = Mathf.Max(0.3f, CooldownMultiplier - percent);
    }
}
