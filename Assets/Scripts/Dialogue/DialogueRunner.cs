// Loads and plays dialogue sequences, blocking input while active.
using System;
using System.Collections;
using UnityEngine;

public class DialogueRunner : MonoBehaviour
{
    public static DialogueRunner Instance { get; private set; }

    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private GameDatabase database;

    private bool isPlaying;
    private bool isReplaying;

    public bool IsPlaying => isPlaying;
    public bool IsReplaying => isReplaying;
    public event Action<string> OnSequenceFinished;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (dialogueUI == null)
            dialogueUI = gameObject.AddComponent<DialogueUI>();

        dialogueUI.BuildIfMissing();

        if (database == null)
            database = GameContentFactory.CreateDefaultDatabase();
    }

    public void PlaySequence(string triggerID)
    {
        if (database == null || isPlaying) return;

        DialogueSequence sequence = ResolveSequence(triggerID);
        if (sequence == null || sequence.lines == null || sequence.lines.Length == 0)
            return;

        StartCoroutine(PlaySequenceRoutine(sequence, false));
    }

    public void PlaySequence(DialogueSequence sequence)
    {
        if (sequence == null || isPlaying) return;
        StartCoroutine(PlaySequenceRoutine(sequence, false));
    }

    public void ReplaySequence(string triggerID)
    {
        if (isPlaying) return;

        DialogueSequence sequence = ResolveSequence(triggerID);
        if (sequence == null || sequence.lines == null || sequence.lines.Length == 0)
            return;

        StartCoroutine(PlaySequenceRoutine(sequence, true));
    }

    public void Abort()
    {
        StopAllCoroutines();
        isPlaying = false;
        isReplaying = false;
        dialogueUI?.Hide();
        GameplayStateManager.Instance?.SetDialogueActive(false);
    }

    public string GetSequenceDetail(string triggerID)
    {
        DialogueSequence sequence = ResolveSequence(triggerID);
        if (sequence == null || sequence.lines == null)
            return string.Empty;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine($"<b>{sequence.sequenceName}</b>");
        sb.AppendLine();
        foreach (DialogueLine line in sequence.lines)
        {
            if (line == null) continue;
            sb.AppendLine($"<b>{line.speakerName}:</b> {line.lineText}");
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private DialogueSequence ResolveSequence(string triggerID)
    {
        if (string.IsNullOrEmpty(triggerID))
            return null;

        if (DialogueHistory.TryGetStoredSequence(triggerID, out string storedName, out DialogueLine[] storedLines))
            return CreateRuntimeSequence(triggerID, storedName, storedLines);

        if (database != null)
        {
            DialogueSequence fromDb = database.GetSequence(triggerID);
            if (fromDb != null)
                return fromDb;
        }

        return NpcDialoguePools.GetSequenceByTriggerId(triggerID);
    }

    private static DialogueSequence CreateRuntimeSequence(string triggerId, string sequenceName, DialogueLine[] lines)
    {
        DialogueSequence seq = ScriptableObject.CreateInstance<DialogueSequence>();
        seq.triggerID = triggerId;
        seq.sequenceName = sequenceName;
        seq.lines = lines;
        return seq;
    }

    private IEnumerator PlaySequenceRoutine(DialogueSequence sequence, bool replay)
    {
        isPlaying = true;
        isReplaying = replay;
        GameplayStateManager.Instance?.SetDialogueActive(true);

        if (!replay)
            DialogueHistory.Register(sequence);

        for (int lineIndex = 0; lineIndex < sequence.lines.Length;)
        {
            dialogueUI.ShowLine(sequence.lines[lineIndex]);

            while (true)
            {
                if (dialogueUI.BackRequested())
                {
                    if (lineIndex > 0)
                        lineIndex--;
                    break;
                }

                if (dialogueUI.TryAdvanceLine())
                {
                    lineIndex++;
                    break;
                }

                yield return null;
            }
        }

        dialogueUI.Hide();

        string triggerId = sequence.triggerID;
        isPlaying = false;
        isReplaying = false;
        GameplayStateManager.Instance?.SetDialogueActive(false);

        if (!replay)
            OnSequenceFinished?.Invoke(triggerId);
    }
}
