// ScriptableObject with ordered NPC lines and a trigger ID.
using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string speakerName;
    public Color speakerColor = Color.white;
    [TextArea(2, 6)] public string lineText;
}

[CreateAssetMenu(fileName = "DialogueSequence", menuName = "Syntax Realm/Dialogue Sequence")]
public class DialogueSequence : ScriptableObject
{
    public string sequenceName;
    public string triggerID;
    public DialogueLine[] lines;
}
