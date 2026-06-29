// ScriptableObject for a single multiple-choice quiz question.
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuiz", menuName = "Syntax Realm/Quiz")]
public class QuizData : ScriptableObject
{
    public string quizId;
    public string speakerName = "Barbara Liskov";
    public Color speakerColor = new Color(0.85f, 0.65f, 1f);
    [TextArea(2, 4)] public string question;
    public string[] options = new string[4];
    public int correctIndex;
    [TextArea(2, 4)] public string correctFeedback;
    [TextArea(2, 6)] public string wrongFeedback;
    public string rewardDescription;
}
