// Saves codex unlocks, upgrades, and run stats to PlayerPrefs.
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MetaProgressData
{
    public List<string> unlockedCodex = new List<string>();
    public List<string> discoveredQuizzes = new List<string>();
    public string selectedWeaponId = "scythe";
    public int selectedWeaponIndex;
    public int totalDeaths;
    public int totalRuns;
    public int totalFragmentsEarned;
    public int spentFragments;
    public int maxHealthUpgradeLevel;
    public int damageUpgradeLevel;
    public int speedUpgradeLevel;
    public int dashUpgradeLevel;
    public int secretMinigameProgress;
    public List<string> completedMinigameIds = new List<string>();
    public List<string> unlockedWeaponIds = new List<string> { "scythe", "sword" };
    public List<string> npcDialogueKeys = new List<string>();
    public List<int> npcDialogueIndices = new List<int>();
    public List<string> defeatedBosses = new List<string>();
}

public static class MetaProgressSave
{
    private const string SaveKey = "SyntaxRealm_MetaProgress_v1";

    private static MetaProgressData data;
    public static MetaProgressData Data => data ??= Load();

    public static void LoadOrCreate()
    {
        data = Load();
    }

    public static void Save()
    {
        if (data == null) data = new MetaProgressData();
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    private static MetaProgressData Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return new MetaProgressData();

        try
        {
            return JsonUtility.FromJson<MetaProgressData>(PlayerPrefs.GetString(SaveKey))
                   ?? new MetaProgressData();
        }
        catch
        {
            return new MetaProgressData();
        }
    }

    public static void UnlockCodex(string id)
    {
        if (string.IsNullOrEmpty(id) || Data.unlockedCodex.Contains(id)) return;
        Data.unlockedCodex.Add(id);
        Save();
    }

    public static bool IsCodexUnlocked(string id) => Data.unlockedCodex.Contains(id);

    public static void RecordBossDefeated(string bossId)
    {
        if (string.IsNullOrEmpty(bossId) || Data.defeatedBosses.Contains(bossId)) return;
        Data.defeatedBosses.Add(bossId);
        Save();
    }

    public static bool HasDefeatedBoss(string bossId) => Data.defeatedBosses.Contains(bossId);

    public static bool HasShownBossHubDialogue(string key) => Data.npcDialogueKeys.Contains(key);

    public static void MarkHubVisitAfterBoss(string key)
    {
        if (!Data.npcDialogueKeys.Contains(key))
        {
            Data.npcDialogueKeys.Add(key);
            Save();
        }
    }

    public static void DiscoverQuiz(string quizId)
    {
        if (string.IsNullOrEmpty(quizId) || Data.discoveredQuizzes.Contains(quizId)) return;
        Data.discoveredQuizzes.Add(quizId);
        Save();
    }

    public static void SetSelectedWeapon(int index)
    {
        Data.selectedWeaponIndex = Mathf.Max(0, index);
        Save();
    }

    public static void SetSelectedWeaponId(string weaponId)
    {
        if (string.IsNullOrEmpty(weaponId)) return;
        Data.selectedWeaponId = weaponId;
        Save();
    }

    public static string GetSelectedWeaponId()
    {
        if (!string.IsNullOrEmpty(Data.selectedWeaponId))
            return Data.selectedWeaponId;
        return Data.selectedWeaponIndex switch
        {
            1 => "sword",
            2 => "bow",
            3 => "hammer",
            4 => "volatile_edge",
            _ => "scythe"
        };
    }

    public static int GetNpcDialogueIndex(string npcId)
    {
        int idx = Data.npcDialogueKeys.IndexOf(npcId);
        return idx >= 0 ? Data.npcDialogueIndices[idx] : 0;
    }

    public static void AdvanceNpcDialogueIndex(string npcId, int poolSize)
    {
        if (poolSize <= 0) return;

        int idx = Data.npcDialogueKeys.IndexOf(npcId);
        if (idx < 0)
        {
            Data.npcDialogueKeys.Add(npcId);
            Data.npcDialogueIndices.Add(1 % poolSize);
        }
        else
        {
            Data.npcDialogueIndices[idx] = (Data.npcDialogueIndices[idx] + 1) % poolSize;
        }

        Save();
    }

    public static void RecordDeath()
    {
        Data.totalDeaths++;
        Save();
    }

    public static void RecordRunStarted()
    {
        Data.totalRuns++;
        Save();
    }

    public static void AddLifetimeFragments(int amount)
    {
        if (amount <= 0) return;
        Data.totalFragmentsEarned += amount;
        Save();
    }

    public static int AvailableFragments()
    {
        return Mathf.Max(0, Data.totalFragmentsEarned - Data.spentFragments);
    }

    public static bool TrySpendFragments(int cost)
    {
        if (cost <= 0 || AvailableFragments() < cost)
            return false;

        Data.spentFragments += cost;
        Save();
        return true;
    }

    public static bool IsWeaponUnlocked(string weaponId)
    {
        return !string.IsNullOrEmpty(weaponId) && Data.unlockedWeaponIds.Contains(weaponId);
    }

    public static void UnlockWeapon(string weaponId)
    {
        if (string.IsNullOrEmpty(weaponId) || Data.unlockedWeaponIds.Contains(weaponId))
            return;

        Data.unlockedWeaponIds.Add(weaponId);
        Save();
    }

    public static int GetMaxHealthBonus() => Data.maxHealthUpgradeLevel * 15;

    public static float GetDamageMultiplier() => 1f + Data.damageUpgradeLevel * 0.05f;

    public static float GetSpeedMultiplier() => 1f + Data.speedUpgradeLevel * 0.06f;

    public static float GetDashCooldownMultiplier() => Mathf.Max(0.55f, 1f - Data.dashUpgradeLevel * 0.07f);

    public const int SecretMinigamesRequired = 4;

    public static bool IsMinigameCompleted(string id) =>
        !string.IsNullOrEmpty(id) && Data.completedMinigameIds.Contains(id);

    public static void CompleteMinigame(string id, bool secretProgress)
    {
        if (string.IsNullOrEmpty(id) || IsMinigameCompleted(id)) return;
        Data.completedMinigameIds.Add(id);
        if (secretProgress)
            Data.secretMinigameProgress++;
        Save();
    }

    public static int GetSecretMinigameProgress() => Data.secretMinigameProgress;

    public static bool TryUnlockSecretWeapon()
    {
        if (IsWeaponUnlocked("volatile_edge")) return false;
        if (Data.secretMinigameProgress < SecretMinigamesRequired) return false;
        UnlockWeapon("volatile_edge");
        return true;
    }

    public static void ResetAllProgress()
    {
        data = new MetaProgressData();
        Save();
        CodexManager.Instance?.ReloadFromSave();
    }
}
