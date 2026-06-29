// Stores played dialogue IDs and copies for the journal replay log.
using System.Collections.Generic;

public static class DialogueHistory
{
    private static readonly List<Entry> entries = new List<Entry>();
    private static readonly HashSet<string> knownIds = new HashSet<string>();
    private static readonly Dictionary<string, StoredSequence> storedSequences = new Dictionary<string, StoredSequence>();

    public struct Entry
    {
        public string TriggerId;
        public string DisplayName;
    }

    private struct StoredSequence
    {
        public string SequenceName;
        public DialogueLine[] Lines;
    }

    public static IReadOnlyList<Entry> Entries => entries;

    public static void Register(string triggerId, string displayName)
    {
        Register(triggerId, displayName, null, null);
    }

    public static void Register(DialogueSequence sequence)
    {
        if (sequence == null || string.IsNullOrEmpty(sequence.triggerID))
            return;

        Register(sequence.triggerID, sequence.sequenceName, sequence.sequenceName, sequence.lines);
        StoreSequenceCopy(sequence);
    }

    public static void Register(string triggerId, string displayName, string sequenceName, DialogueLine[] lines)
    {
        if (string.IsNullOrEmpty(triggerId))
            return;

        if (!knownIds.Contains(triggerId))
        {
            knownIds.Add(triggerId);
            entries.Add(new Entry
            {
                TriggerId = triggerId,
                DisplayName = string.IsNullOrEmpty(displayName) ? triggerId : displayName
            });
        }

        if (lines != null && lines.Length > 0)
            StoreSequenceCopy(triggerId, sequenceName ?? displayName, lines);
    }

    public static bool TryGetStoredSequence(string triggerId, out string sequenceName, out DialogueLine[] lines)
    {
        if (storedSequences.TryGetValue(triggerId, out StoredSequence stored))
        {
            sequenceName = stored.SequenceName;
            lines = stored.Lines;
            return lines != null && lines.Length > 0;
        }

        sequenceName = null;
        lines = null;
        return false;
    }

    public static void Clear()
    {
        entries.Clear();
        knownIds.Clear();
        storedSequences.Clear();
    }

    private static void StoreSequenceCopy(DialogueSequence sequence)
    {
        StoreSequenceCopy(sequence.triggerID, sequence.sequenceName, sequence.lines);
    }

    private static void StoreSequenceCopy(string triggerId, string sequenceName, DialogueLine[] lines)
    {
        if (string.IsNullOrEmpty(triggerId) || lines == null || lines.Length == 0)
            return;

        DialogueLine[] copy = new DialogueLine[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            DialogueLine source = lines[i];
            copy[i] = source == null
                ? new DialogueLine()
                : new DialogueLine
                {
                    speakerName = source.speakerName,
                    speakerColor = source.speakerColor,
                    lineText = source.lineText
                };
        }

        storedSequences[triggerId] = new StoredSequence
        {
            SequenceName = string.IsNullOrEmpty(sequenceName) ? triggerId : sequenceName,
            Lines = copy
        };
    }
}
