using System;
using System.Collections.Generic;
using UnityEngine;

// Quiz reward stacking: multipliers compound as base * (1 + sum of boost percents).
// RunBuffTracker stores cumulative percent bonuses; DamageMultiplier = 1 + totalDamagePercent.
public static class QuizRewardSystem
{
    private static int damageSmallStacks;
    private static int damageLargeStacks;
    private static int speedSmallStacks;
    private static int speedLargeStacks;
    private static int cooldownStacks;

    public static void ResetStacks()
    {
        damageSmallStacks = 0;
        damageLargeStacks = 0;
        speedSmallStacks = 0;
        speedLargeStacks = 0;
        cooldownStacks = 0;
    }

    public static void ApplySessionReward(int correctCount, System.Random rng, Vector3 fxPos)
    {
        if (correctCount == 1)
            return;

        if (correctCount == 2)
        {
            GrantReward(FindReward("fragment_small"), fxPos);
            return;
        }

        if (correctCount >= 3)
            GrantRandomReward(rng, fxPos);
    }

    public static void GrantRandomReward(System.Random rng, Vector3 fxPos)
    {
        RewardsDataFile config = GameDataLoader.GetRewards();
        if (config?.pool == null || config.pool.Length == 0)
        {
            GrantReward(FindReward("fragment_small"), fxPos);
            return;
        }

        RewardEntryData pick = config.pool[rng.Next(config.pool.Length)];
        if (!CanGrant(pick, config))
        {
            RewardEntryData reroll = config.pool[rng.Next(config.pool.Length)];
            if (!CanGrant(reroll, config))
                pick = FindReward("fragment_small");
            else
                pick = reroll;
        }

        GrantReward(pick, fxPos);
    }

    private static bool CanGrant(RewardEntryData reward, RewardsDataFile config)
    {
        if (reward == null) return false;
        switch (reward.id)
        {
            case "damage_boost_small": return damageSmallStacks < config.damageBoostSmallMax;
            case "damage_boost_large": return damageLargeStacks < config.damageBoostLargeMax;
            case "speed_boost_small": return speedSmallStacks < config.speedBoostSmallMax;
            case "speed_boost_large": return speedLargeStacks < config.speedBoostLargeMax;
            case "cooldown_reduction": return cooldownStacks < config.cooldownReductionMax;
            default: return true;
        }
    }

    private static RewardEntryData FindReward(string id)
    {
        RewardsDataFile config = GameDataLoader.GetRewards();
        if (config?.pool == null) return null;
        foreach (RewardEntryData r in config.pool)
            if (r != null && r.id == id) return r;
        return null;
    }

    public static void GrantReward(RewardEntryData reward, Vector3 fxPos)
    {
        if (reward == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerWallet wallet = player != null ? player.GetComponent<PlayerWallet>() : null;
        Health health = player != null ? player.GetComponent<Health>() : null;
        RunManager run = RunManager.Instance;

        switch (reward.id)
        {
            case "fragment_small":
            case "fragment_large":
                wallet?.Add(reward.fragmentAmount);
                run?.AddBonusScore(reward.fragmentAmount * 5);
                break;
            case "damage_boost_small":
                damageSmallStacks++;
                RunBuffTracker.AddDamageBoost(reward.damagePercent);
                run?.AddBonusScore(80);
                break;
            case "damage_boost_large":
                damageLargeStacks++;
                RunBuffTracker.AddDamageBoost(reward.damagePercent);
                run?.AddBonusScore(120);
                break;
            case "speed_boost_small":
                speedSmallStacks++;
                RunBuffTracker.AddSpeedBoost(reward.speedPercent);
                run?.AddBonusScore(80);
                break;
            case "speed_boost_large":
                speedLargeStacks++;
                RunBuffTracker.AddSpeedBoost(reward.speedPercent);
                run?.AddBonusScore(120);
                break;
            case "health_up":
                if (health != null) health.IncreaseMaxHealth(reward.maxHpBonus);
                run?.AddBonusScore(100);
                break;
            case "cooldown_reduction":
                cooldownStacks++;
                RunBuffTracker.AddCooldownReduction(reward.cooldownPercent);
                run?.AddBonusScore(90);
                break;
        }

        RewardFeedback.Show(fxPos, reward.displayName, "Quiz reward", Color.cyan);
        ScreenShake.AddTrauma(0.12f);
    }
}
