// ScriptableObject index of all game content assets.
using UnityEngine;

[CreateAssetMenu(fileName = "GameDatabase", menuName = "Syntax Realm/Game Database")]
public class GameDatabase : ScriptableObject
{
    public ItemData[] items;
    public DialogueSequence[] dialogueSequences;
    public CodexEntry[] codexEntries;
    public QuizData[] quizzes;

    public DialogueSequence GetSequence(string triggerID)
    {
        if (dialogueSequences == null) return null;
        foreach (DialogueSequence seq in dialogueSequences)
        {
            if (seq != null && seq.triggerID == triggerID)
                return seq;
        }
        return null;
    }

    public CodexEntry GetCodexEntry(string unlockID)
    {
        if (codexEntries == null) return null;
        foreach (CodexEntry entry in codexEntries)
        {
            if (entry != null && entry.unlockID == unlockID)
                return entry;
        }
        return null;
    }

    public ItemData GetItem(string itemName)
    {
        if (items == null) return null;
        foreach (ItemData item in items)
        {
            if (item != null && item.itemName == itemName)
                return item;
        }
        return null;
    }

    public QuizData GetQuiz(string quizId)
    {
        if (quizzes == null) return null;
        foreach (QuizData quiz in quizzes)
        {
            if (quiz != null && quiz.quizId == quizId)
                return quiz;
        }
        return null;
    }
}
