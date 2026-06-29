// ScriptableObject holding one unlockable journal article.
using UnityEngine;

[CreateAssetMenu(fileName = "CodexEntry", menuName = "Syntax Realm/Codex Entry")]
public class CodexEntry : ScriptableObject
{
    public string title;
    public string unlockID;
    [TextArea(3, 8)] public string body;
    [TextArea(5, 20)] public string extendedDetail;
    [TextArea(2, 6)] public string codeSample;
    public string source;
    public bool unlocked;
}
