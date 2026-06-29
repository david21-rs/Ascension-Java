// Data shape for one hub terminal coding puzzle.
using UnityEngine;

public enum MinigameDifficulty
{
    VeryEasy,
    Easy,
    Medium,
    MediumHard
}

public enum MinigameType
{
    FillBlank,
    SpotBug,
    PredictOutput
}

[System.Serializable]
public class JavaMinigameChallenge
{
    public string id;
    public MinigameDifficulty difficulty;
    public MinigameType type;
    public string title;
    public string codeSnippet;
    public string question;
    public string[] options;
    public int correctIndex;
    public string successFeedback;
    public string failFeedback;
    public int fragmentReward;
    public bool grantsSecretProgress;
}
