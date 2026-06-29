// Fires scripted dialogue on room clears and story beats.
using System.Collections.Generic;
using UnityEngine;

public class DialogueTriggerManager : MonoBehaviour
{
    [SerializeField] private GameDatabase database;
    [SerializeField] private bool playOpeningOnStart = false;

    private readonly HashSet<string> playedTriggers = new HashSet<string>();
    private int clearedRooms;

    void Awake()
    {
        if (database == null)
            database = GameContentFactory.CreateDefaultDatabase();
    }

    void OnEnable()
    {
        EnemyEvents.OnEnemyKilled += HandleEnemyKilled;

        if (DialogueRunner.Instance != null)
            DialogueRunner.Instance.OnSequenceFinished += HandleSequenceFinished;
    }

    void OnDisable()
    {
        EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;

        if (DialogueRunner.Instance != null)
            DialogueRunner.Instance.OnSequenceFinished -= HandleSequenceFinished;
    }

    void Start()
    {
        if (playOpeningOnStart)
            StartOpeningSequence();
    }

    public void ResetSession()
    {
        playedTriggers.Clear();
        clearedRooms = 0;
        DialogueHistory.Clear();
        QuizManager.Instance?.ResetSession();
    }

    public void StartOpeningSequence()
    {
        if (playedTriggers.Contains("opening"))
        {
            GameplayStateManager.Instance?.EndRunIntro();
            return;
        }

        GameplayStateManager.Instance?.BeginRunIntro();
        TryPlayOnce("opening");
    }

    public void TryPlayOnce(string triggerID)
    {
        if (playedTriggers.Contains(triggerID)) return;
        if (DialogueRunner.Instance == null) return;

        DialogueSequence seq = database.GetSequence(triggerID);
        if (seq == null) return;

        playedTriggers.Add(triggerID);
        DialogueHistory.Register(triggerID, seq.sequenceName);
        DialogueRunner.Instance.PlaySequence(seq);
    }

    public void PlayEveryTime(string triggerID)
    {
        if (DialogueRunner.Instance == null) return;

        DialogueSequence seq = database.GetSequence(triggerID);
        if (seq == null) return;

        DialogueHistory.Register(triggerID, seq.sequenceName);
        DialogueRunner.Instance.PlaySequence(seq);
    }

    public void OnRoomCleared()
    {
        clearedRooms++;
        if (clearedRooms == 1)
            TryPlayOnce("first_room_cleared");
    }

    public void OnPlayerDied()
    {
        PlayEveryTime("death");
    }

    private void HandleSequenceFinished(string triggerID)
    {
        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsReplaying)
            return;

        if (triggerID == "opening")
            GameplayStateManager.Instance?.EndRunIntro();
    }

    private void HandleEnemyKilled(GameObject enemy)
    {
        if (ProceduralDungeonGenerator.IsBusy) return;
        if (!GameplayStateManager.CanSimulate()) return;
        if (enemy == null) return;

        string trigger = GetKillTrigger(enemy);
        if (!string.IsNullOrEmpty(trigger))
            TryPlayOnce(trigger);
    }

    private static string GetKillTrigger(GameObject enemy)
    {
        if (enemy.GetComponent<NullPointerEnemy>() != null) return "kill_nullpointer";
        if (enemy.GetComponent<StackOverflowEnemy>() != null) return "kill_stackoverflow";
        if (enemy.GetComponent<OutOfMemoryEnemy>() != null) return "kill_outofmemory";
        if (enemy.GetComponent<ConcurrentModificationEnemy>() != null) return "kill_concurrentmod";
        if (enemy.GetComponent<ClassCastEnemy>() != null) return "kill_classcast";
        if (enemy.GetComponent<ArrayIndexOutOfBoundsEnemy>() != null) return "kill_arrayindex";
        if (enemy.GetComponent<IllegalStateEnemy>() != null) return "kill_illegalstate";
        if (enemy.GetComponent<DeadLockEnemy>() != null) return "kill_deadlock";
        if (enemy.GetComponent<RaceConditionEnemy>() != null) return "kill_racecondition";
        if (enemy.GetComponent<BufferOverflowEnemy>() != null) return "kill_bufferoverflow";
        if (enemy.GetComponent<UnsupportedOperationEnemy>() != null) return "kill_unsupportedoperation";
        if (enemy.GetComponent<SecurityExceptionEnemy>() != null) return "kill_securityexception";
        return null;
    }
}
