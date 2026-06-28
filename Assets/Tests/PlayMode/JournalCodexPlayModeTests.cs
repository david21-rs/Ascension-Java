using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class JournalCodexPlayModeTests
{
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SyntaxRealmTestHelpers.PrepareDungeonRunState();
        GameDataLoader.EnsureLoaded();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);
    }

    [UnityTest]
    public IEnumerator DialogueLogUI_Toggle_DoesNotSoftLock()
    {
        GameObject go = new GameObject("DialogueLogUI");
        DialogueLogUI journal = go.AddComponent<DialogueLogUI>();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        journal.Show();
        yield return null;
        Assert.IsTrue(GameplayStateManager.Instance.IsDialogueLogOpen);

        journal.Hide();
        yield return null;
        Assert.IsFalse(GameplayStateManager.Instance.IsDialogueLogOpen);
        Assert.IsTrue(Time.timeScale > 0f);

        Object.Destroy(go);
    }

    [UnityTest]
    public IEnumerator CodexUI_Toggle_DoesNotSoftLock()
    {
        GameObject codexGo = new GameObject("CodexUI");
        CodexUI codex = codexGo.AddComponent<CodexUI>();
        GameObject managerGo = new GameObject("CodexManager");
        managerGo.AddComponent<CodexManager>();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        codex.Toggle();
        yield return null;
        Assert.IsTrue(GameplayStateManager.Instance.IsCodexOpen);

        codex.Close();
        yield return null;
        Assert.IsFalse(GameplayStateManager.Instance.IsCodexOpen);

        Object.Destroy(codexGo);
        Object.Destroy(managerGo);
    }

    [UnityTest]
    public IEnumerator CodexManager_UnlocksOnEnemyKill()
    {
        GameObject managerGo = new GameObject("CodexManager");
        CodexManager manager = managerGo.AddComponent<CodexManager>();
        yield return null;

        GameObject enemy = new GameObject("TestEnemy");
        enemy.AddComponent<NullPointerEnemy>();
        EnemyEvents.RaiseEnemyKilled(enemy);
        yield return null;

        Assert.IsTrue(manager.IsUnlocked("nullpointer"),
            "Killing NullPointerEnemy should unlock codex entry");

        Object.Destroy(enemy);
        Object.Destroy(managerGo);
    }

    [UnityTest]
    public IEnumerator JournalEntry_LoadsForEveryEnemyId()
    {
        string[] ids =
        {
            "nullpointer", "stackoverflow", "outofmemory", "concurrentmod",
            "classcast", "arrayindex", "illegalstate", "deadlock",
            "racecondition", "bufferoverflow", "unsupportedoperation", "securityexception",
            "boss_garbagecollector", "boss_jvm", "boss_java"
        };

        foreach (string id in ids)
        {
            JournalEntryData entry = GameDataLoader.GetJournalEntry(id);
            Assert.IsNotNull(entry, $"Journal entry missing at runtime for {id}");
        }

        yield return null;
    }
}
