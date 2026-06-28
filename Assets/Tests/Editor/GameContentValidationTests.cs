using System.Collections.Generic;
using NUnit.Framework;

public class GameContentValidationTests
{
    static readonly string[] NormalEnemyJournalIds =
    {
        "nullpointer", "stackoverflow", "outofmemory", "concurrentmod",
        "classcast", "arrayindex", "illegalstate", "deadlock",
        "racecondition", "bufferoverflow", "unsupportedoperation", "securityexception"
    };

    static readonly string[] BossJournalIds =
    {
        "boss_garbagecollector", "boss_jvm", "boss_java"
    };

    [SetUp]
    public void SetUp() => GameDataLoader.EnsureLoaded();

    [Test]
    public void EveryNormalEnemy_HasJournalEntry()
    {
        foreach (string id in NormalEnemyJournalIds)
        {
            JournalEntryData entry = GameDataLoader.GetJournalEntry(id);
            Assert.IsNotNull(entry, $"Missing journal entry for {id}");
            Assert.IsFalse(string.IsNullOrWhiteSpace(entry.name), $"{id} journal name empty");
            Assert.IsFalse(string.IsNullOrWhiteSpace(entry.behavior), $"{id} journal behavior empty");
        }
    }

    [Test]
    public void EveryBoss_HasJournalEntry()
    {
        foreach (string id in BossJournalIds)
        {
            JournalEntryData entry = GameDataLoader.GetJournalEntry(id);
            Assert.IsNotNull(entry, $"Missing journal entry for {id}");
            Assert.IsFalse(string.IsNullOrWhiteSpace(entry.name), $"{id} boss journal name empty");
        }
    }

    [Test]
    public void EveryNormalEnemy_HasQuizQuestions()
    {
        var seen = new HashSet<string>();
        for (int act = 0; act < 3; act++)
        {
            foreach (QuizQuestionData q in GameDataLoader.GetQuestionsForAct(act))
            {
                if (q != null && !string.IsNullOrEmpty(q.enemyId))
                    seen.Add(q.enemyId);
            }
        }

        foreach (string id in NormalEnemyJournalIds)
            Assert.IsTrue(seen.Contains(id), $"No quiz questions tagged for enemy {id}");
    }

    [Test]
    public void QuizQuestions_HaveValidStructure()
    {
        GameDataLoader.EnsureLoaded();
        int total = 0;
        for (int act = 0; act < 3; act++)
        {
            foreach (QuizQuestionData q in GameDataLoader.GetQuestionsForAct(act))
            {
                total++;
                Assert.IsFalse(string.IsNullOrWhiteSpace(q.question), "Quiz question text missing");
                string[] options = q.GetOptions();
                Assert.IsNotNull(options, "Quiz options null");
                Assert.GreaterOrEqual(options.Length, 2, "Quiz needs at least 2 options");
                Assert.GreaterOrEqual(q.correctIndex, 0, "Quiz correctIndex invalid");
                Assert.Less(q.correctIndex, options.Length, "Quiz correctIndex out of range");
            }
        }

        Assert.GreaterOrEqual(total, 48, "Expected at least 48 act-scoped quiz questions");
    }

    [Test]
    public void EnemyRegistry_MapsAllJournalIdsToQuizIds()
    {
        foreach (string id in NormalEnemyJournalIds)
        {
            string quizId = EnemyRegistry.GetQuizIdForCodex(id);
            Assert.IsFalse(string.IsNullOrEmpty(quizId), $"No codex quiz mapping for {id}");
            Assert.IsTrue(quizId.StartsWith("quiz_"), $"{id} quiz id should start with quiz_");
        }
    }

    [Test]
    public void DungeonTierPlanner_MatchesExpectedRoomCounts()
    {
        int tiers = DungeonTierPlanner.GetTierCount(12);
        Assert.AreEqual(3, tiers);
        Assert.AreEqual(24, DungeonTierPlanner.CombatRoomsPerTier * tiers);
    }
}
