// Tracks which journal entries the player has unlocked.
using System.Collections.Generic;

using UnityEngine;



public class CodexManager : MonoBehaviour

{

    public static CodexManager Instance { get; private set; }



    [SerializeField] private GameDatabase database;

    private readonly HashSet<string> unlockedIds = new HashSet<string>();



    void Awake()

    {

        if (Instance != null && Instance != this)

        {

            Destroy(gameObject);

            return;

        }



        Instance = this;

        GameDataLoader.EnsureLoaded();



        if (database == null)

            database = GameContentFactory.CreateDefaultDatabase();



        foreach (string id in MetaProgressSave.Data.unlockedCodex)

            unlockedIds.Add(id);

    }

    public void ReloadFromSave()
    {
        unlockedIds.Clear();
        foreach (string id in MetaProgressSave.Data.unlockedCodex)
            unlockedIds.Add(id);
    }



    void OnEnable() => EnemyEvents.OnEnemyKilled += HandleEnemyKilled;

    void OnDisable() => EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;



    public bool IsUnlocked(string unlockID) => unlockedIds.Contains(unlockID);



    public CodexEntry GetEntry(string unlockID)

    {

        CodexEntry entry = database.GetCodexEntry(unlockID);

        if (entry != null && unlockedIds.Contains(unlockID))

            entry.unlocked = true;

        return entry;

    }



    public IEnumerable<CodexEntry> GetUnlockedEntries()

    {

        foreach (CodexEntry entry in database.codexEntries)

        {

            if (entry != null && unlockedIds.Contains(entry.unlockID))

                yield return entry;

        }

    }



    public void UnlockEntry(string unlockId)

    {

        if (string.IsNullOrEmpty(unlockId) || unlockedIds.Contains(unlockId)) return;



        unlockedIds.Add(unlockId);

        MetaProgressSave.UnlockCodex(unlockId);



        CodexEntry entry = database.GetCodexEntry(unlockId);

        if (entry != null)

        {

            entry.unlocked = true;

            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)

            {

                CombatTextManager.Show(player.transform.position + Vector3.up * 2.2f,

                    $"Journal: {entry.title}", new Color(0.55f, 0.85f, 1f), CombatTextType.Heal);

            }

        }



        Debug.Log($"Codex unlocked: {unlockId}");

    }



    private void HandleEnemyKilled(GameObject enemy)

    {

        if (!EnemyRegistry.IsJournalUnlockTarget(enemy)) return;

        string id = EnemyRegistry.GetJournalId(enemy);

        if (string.IsNullOrEmpty(id) || unlockedIds.Contains(id)) return;

        UnlockEntry(id);

    }



    public static string GetCodexIdForPrefab(GameObject prefab)

    {

        if (prefab == null) return null;

        return EnemyRegistry.GetJournalId(prefab);

    }



    public static string GetQuizIdForCodex(string codexId) => EnemyRegistry.GetQuizIdForCodex(codexId);

}

