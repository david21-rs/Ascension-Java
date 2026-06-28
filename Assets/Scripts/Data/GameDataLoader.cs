using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Loads journal, quiz, dialogue, and reward data from JSON in StreamingAssets.
// Conflict note: existing project uses GameContentFactory for runtime SO creation;
// JSON files are the source of truth for text content per cursor_prompt.
public static class GameDataLoader
{
    private static bool loaded;
    private static JournalDataFile journalData;
    private static QuizDataFile quizData;
    private static NpcDialogueDataFile npcDialogueData;
    private static RewardsDataFile rewardsData;

    public static void EnsureLoaded()
    {
        if (loaded) return;
        loaded = true;

        journalData = LoadJson<JournalDataFile>("journal_entries.json");
        quizData = LoadJson<QuizDataFile>("quiz_data.json");
        npcDialogueData = LoadJson<NpcDialogueDataFile>("npc_dialogue.json");
        rewardsData = LoadJson<RewardsDataFile>("rewards.json");

        if (journalData == null) journalData = new JournalDataFile();
        if (quizData == null) quizData = new QuizDataFile();
        if (npcDialogueData == null) npcDialogueData = new NpcDialogueDataFile();
        if (rewardsData == null) rewardsData = RewardsDataFile.CreateDefault();
    }

    public static JournalEntryData GetJournalEntry(string id)
    {
        EnsureLoaded();
        if (journalData?.entries == null) return null;
        foreach (JournalEntryData e in journalData.entries)
            if (e != null && e.id == id) return e;
        return null;
    }

    public static List<QuizQuestionData> GetQuestionsForAct(int actIndex)
    {
        EnsureLoaded();
        var result = new List<QuizQuestionData>();
        if (quizData?.questions == null) return result;

        string[] actEnemies = actIndex switch
        {
            0 => new[] { "nullpointer", "stackoverflow", "outofmemory", "concurrentmod" },
            1 => new[] { "classcast", "arrayindex", "illegalstate", "deadlock" },
            2 => new[] { "racecondition", "bufferoverflow", "unsupportedoperation", "securityexception" },
            _ => Array.Empty<string>()
        };

        foreach (QuizQuestionData q in quizData.questions)
        {
            if (q == null) continue;
            foreach (string eid in actEnemies)
            {
                if (q.enemyId == eid)
                {
                    result.Add(q);
                    break;
                }
            }
        }
        return result;
    }

    public static List<QuizQuestionData> GetQuestionsForEncountered(int actIndex, IEnumerable<string> encounteredEnemyIds)
    {
        var encountered = new HashSet<string>();
        if (encounteredEnemyIds != null)
        {
            foreach (string id in encounteredEnemyIds)
            {
                if (!string.IsNullOrEmpty(id))
                    encountered.Add(id);
            }
        }

        List<QuizQuestionData> actPool = GetQuestionsForAct(actIndex);
        if (encountered.Count == 0)
            return actPool;

        var filtered = new List<QuizQuestionData>();
        foreach (QuizQuestionData q in actPool)
        {
            if (q != null && encountered.Contains(q.enemyId))
                filtered.Add(q);
        }

        return filtered.Count > 0 ? filtered : actPool;
    }

    public static NpcBossDialogueData GetBossDialogue(string bossId, bool firstVisit)
    {
        EnsureLoaded();
        if (npcDialogueData?.bossDialogues == null) return null;
        foreach (NpcBossDialogueData d in npcDialogueData.bossDialogues)
        {
            if (d != null && d.bossId == bossId)
                return d;
        }
        return null;
    }

    public static RewardsDataFile GetRewards() { EnsureLoaded(); return rewardsData; }

    private static T LoadJson<T>(string fileName) where T : class
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Data", fileName);
        try
        {
            if (!File.Exists(path))
            {
                Debug.LogWarning($"GameDataLoader: missing {path}");
                return null;
            }
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"GameDataLoader: failed to load {fileName}: {ex.Message}");
            return null;
        }
    }
}

[Serializable]
public class JournalDataFile { public JournalEntryData[] entries; }

[Serializable]
public class JournalEntryData
{
    public string id;
    public string name;
    public string concept;
    public string behavior;
    public string weakness;
    public string educationalNote;
    public string source;
    public string lore;
}

[Serializable]
public class QuizDataFile { public QuizQuestionData[] questions; }

[Serializable]
public class QuizQuestionData
{
    public string enemyId;
    public string question;
    public string optionA;
    public string optionB;
    public string optionC;
    public string optionD;
    public int correctIndex;

    public string[] GetOptions() => new[] { optionA, optionB, optionC, optionD };
}

[Serializable]
public class NpcDialogueDataFile { public NpcBossDialogueData[] bossDialogues; }

[Serializable]
public class NpcBossDialogueData
{
    public string bossId;
    public NpcBossLine[] npcLines;
}

[Serializable]
public class NpcBossLine
{
    public string npcId;
    public string speakerName;
    public string firstVisitLine;
    public string returnLine;
}

[Serializable]
public class RewardsDataFile
{
    public RewardEntryData[] pool;
    public int damageBoostSmallMax = 3;
    public int damageBoostLargeMax = 2;
    public int speedBoostSmallMax = 3;
    public int speedBoostLargeMax = 2;
    public int cooldownReductionMax = 2;

    public static RewardsDataFile CreateDefault()
    {
        return new RewardsDataFile
        {
            pool = new[]
            {
                new RewardEntryData { id = "fragment_small", displayName = "+15 Fragments", fragmentAmount = 15 },
                new RewardEntryData { id = "fragment_large", displayName = "+40 Fragments", fragmentAmount = 40 },
                new RewardEntryData { id = "damage_boost_small", displayName = "+10% Damage", damagePercent = 0.1f },
                new RewardEntryData { id = "damage_boost_large", displayName = "+25% Damage", damagePercent = 0.25f },
                new RewardEntryData { id = "speed_boost_small", displayName = "+10% Speed", speedPercent = 0.1f },
                new RewardEntryData { id = "speed_boost_large", displayName = "+20% Speed", speedPercent = 0.2f },
                new RewardEntryData { id = "health_up", displayName = "+1 Max HP", maxHpBonus = 1 },
                new RewardEntryData { id = "cooldown_reduction", displayName = "-15% Cooldown", cooldownPercent = 0.15f }
            }
        };
    }
}

[Serializable]
public class RewardEntryData
{
    public string id;
    public string displayName;
    public int fragmentAmount;
    public float damagePercent;
    public float speedPercent;
    public int maxHpBonus;
    public float cooldownPercent;
}
