// Runs quiz UI sessions, tracks scores, and applies rewards.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance { get; private set; }

    [SerializeField] private GameDatabase database;

    private QuizUI quizUI;
    private readonly HashSet<string> playedQuizzes = new HashSet<string>();
    private readonly Dictionary<string, QuizData> runtimeQuizzes = new Dictionary<string, QuizData>();
    private readonly Dictionary<string, QuizSessionState> quizSessions = new Dictionary<string, QuizSessionState>();
    private bool isPlaying;
    private bool skipRequested;
    private QuizRoom activeQuizRoom;

    public bool IsPlaying => isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (database == null)
            database = GameContentFactory.CreateDefaultDatabase();

        quizUI = gameObject.AddComponent<QuizUI>();
        quizUI.BuildIfMissing();
    }

    public void ResetSession()
    {
        AbortSession();
        playedQuizzes.Clear();
        runtimeQuizzes.Clear();
        quizSessions.Clear();
    }

    public void AbortSession()
    {
        skipRequested = true;
        StopAllCoroutines();
        isPlaying = false;
        skipRequested = false;
        activeQuizRoom = null;
        quizUI?.Hide();
        GameplayStateManager.Instance?.SetDialogueActive(false);
    }

    public void ClearRuntimeQuizzes()
    {
        runtimeQuizzes.Clear();
        quizSessions.Clear();
    }

    public void RegisterQuizSession(string quizId, QuizQuestionData[] questions)
    {
        if (string.IsNullOrEmpty(quizId) || questions == null) return;
        quizSessions[quizId] = new QuizSessionState { questions = questions, currentIndex = 0, correctCount = 0 };
    }

    public void RegisterRuntimeQuiz(QuizData quiz)
    {
        if (quiz == null || string.IsNullOrEmpty(quiz.quizId)) return;
        runtimeQuizzes[quiz.quizId] = quiz;
    }

    public void StartQuizFromNpc(string quizId, QuizRoom quizRoom)
    {
        if (string.IsNullOrEmpty(quizId) || isPlaying) return;

        QuizData quiz = ResolveQuiz(quizId);
        if (quiz == null) return;

        MetaProgressSave.DiscoverQuiz(quizId);
        bool randomReward = quizId.StartsWith("quiz_act", System.StringComparison.Ordinal)
            || quizId.StartsWith("quiz_intermission_", System.StringComparison.Ordinal);
        StartCoroutine(PlayQuizRoutine(quiz, quizRoom, allowRepeat: true, grantRewards: true, randomReward));
    }

    public void StartPracticeQuiz()
    {
        if (isPlaying) return;

        var discovered = MetaProgressSave.Data.discoveredQuizzes;
        if (discovered == null || discovered.Count == 0) return;

        if (QuizPickerUI.Instance == null)
            new GameObject("QuizPickerUI").AddComponent<QuizPickerUI>();

        if (QuizPickerUI.Instance == null)
            return;

        QuizPickerUI.Instance.Show(discovered, quizId =>
        {
            if (string.IsNullOrEmpty(quizId)) return;
            QuizData quiz = ResolveQuiz(quizId);
            if (quiz == null) return;
            StartCoroutine(PlayQuizRoutine(quiz, null, allowRepeat: true, grantRewards: false, false));
        });
    }

    public void SkipQuizRoom(QuizRoom quizRoom)
    {
        if (quizRoom == null || quizRoom.IsQuizCompleted) return;

        if (isPlaying && activeQuizRoom == quizRoom)
        {
            skipRequested = true;
            return;
        }

        quizRoom.MarkQuizCompleted();
    }

    private QuizData ResolveQuiz(string quizId)
    {
        if (runtimeQuizzes.TryGetValue(quizId, out QuizData runtime))
            return runtime;
        return database?.GetQuiz(quizId);
    }

    private IEnumerator PlayQuizRoutine(QuizData quiz, QuizRoom quizRoom, bool allowRepeat, bool grantRewards, bool randomReward)
    {
        if (!allowRepeat && playedQuizzes.Contains(quiz.quizId))
            yield break;

        isPlaying = true;
        skipRequested = false;
        activeQuizRoom = quizRoom;
        if (!allowRepeat)
            playedQuizzes.Add(quiz.quizId);

        GameplayStateManager.Instance?.SetDialogueActive(true);

        RefreshActQuizSession(quiz);

        bool hasSession = quizSessions.TryGetValue(quiz.quizId, out QuizSessionState session);
        int totalQuestions = hasSession ? session.questions.Length : 1;
        int correctCount = 0;

        for (int q = 0; q < totalQuestions; q++)
        {
            QuizData step = quiz;
            if (hasSession && session.questions[q] != null)
            {
                step = ScriptableObject.CreateInstance<QuizData>();
                step.quizId = quiz.quizId;
                step.speakerName = quiz.speakerName;
                step.speakerColor = quiz.speakerColor;
                step.question = $"({q + 1}/{totalQuestions}) {session.questions[q].question}";
                step.options = session.questions[q].GetOptions();
                step.correctIndex = session.questions[q].correctIndex;
                step.correctFeedback = GetCorrectFeedback(q, totalQuestions);
                step.wrongFeedback = quiz.wrongFeedback;
            }

            bool finished = false;
            bool wasCorrect = false;

            quizUI.ShowQuiz(step, correct =>
            {
                wasCorrect = correct;
                finished = true;
            }, showRewards: false);

            while (!finished && !skipRequested)
                yield return null;

            if (skipRequested) break;
            if (wasCorrect)
            {
                correctCount++;
                AudioManager.Instance?.PlayQuizCorrect();
            }
            else
            {
                AudioManager.Instance?.PlayQuizWrong();
            }
            if (!wasCorrect)
                yield return new WaitForSecondsRealtime(2f);
            else
                yield return new WaitForSecondsRealtime(1.5f);
            quizUI.Hide();
        }

        quizUI.Hide();
        GameplayStateManager.Instance?.SetDialogueActive(false);
        bool skipped = skipRequested;
        isPlaying = false;
        activeQuizRoom = null;
        skipRequested = false;

        quizRoom?.MarkQuizCompleted();

        if (!skipped && grantRewards)
        {
            if (randomReward)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                Vector3 fx = player != null ? player.transform.position + Vector3.up * 2f : Vector3.zero;
                QuizRewardSystem.ApplySessionReward(correctCount, new System.Random(ProceduralDungeonGenerator.CurrentRunSeed + correctCount), fx);
            }
            else
                ApplyReward(quiz);
        }
    }

    private void ApplyRandomIntermissionReward()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        int roll = UnityEngine.Random.Range(0, 3);
        Vector3 fxPos = player.transform.position + Vector3.up * 2f;
        PlayerWallet wallet = player.GetComponent<PlayerWallet>();
        RunManager run = RunManager.Instance;

        switch (roll)
        {
            case 0:
                RunBuffTracker.AddDamageBoost(0.15f);
                run?.AddBonusScore(80);
                RewardFeedback.Show(fxPos, "+15% Damage", "Rest of run", new Color(1f, 0.55f, 0.25f));
                break;
            case 1:
                RunBuffTracker.AddSpeedBoost(0.2f);
                run?.AddBonusScore(80);
                RewardFeedback.Show(fxPos, "+20% Speed", "Rest of run", new Color(0.45f, 0.85f, 1f));
                break;
            default:
                wallet?.Add(10);
                run?.AddBonusScore(100);
                RewardFeedback.Show(fxPos, "+10 Fragments", "+100 Score", Color.cyan);
                break;
        }

        ScreenShake.AddTrauma(0.12f);
    }

    private void ApplyReward(QuizData quiz)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        Health health = player.GetComponent<Health>();
        PlayerWallet wallet = player.GetComponent<PlayerWallet>();
        RunManager run = RunManager.Instance;
        Vector3 fxPos = player.transform.position + Vector3.up * 2f;

        switch (quiz.quizId)
        {
            case "quiz_nullpointer":
                run?.AddBonusScore(100);
                wallet?.Add(5);
                RewardFeedback.Show(fxPos, "+100 Score", "+5 Fragments", Color.cyan);
                break;
            case "quiz_stackoverflow":
                if (health != null)
                {
                    health.Heal(8f);
                    RewardFeedback.Show(fxPos, "+8 HP", "+150 Score", Color.green);
                }
                run?.AddBonusScore(150);
                wallet?.Add(8);
                break;
            case "quiz_outofmemory":
                run?.AddBonusScore(120);
                wallet?.Add(6);
                RewardFeedback.Show(fxPos, "+120 Score", "+6 Fragments", new Color(0.5f, 0.8f, 1f));
                break;
            case "quiz_concurrentmod":
                run?.AddBonusScore(200);
                wallet?.Add(10);
                RewardFeedback.Show(fxPos, "+200 Score", "+10 Fragments", new Color(0.85f, 0.65f, 1f));
                break;
            default:
                if (quiz.quizId.StartsWith("quiz_intermission_", StringComparison.Ordinal))
                    ApplyRandomIntermissionReward();
                else
                {
                    run?.AddBonusScore(75);
                    wallet?.Add(3);
                    RewardFeedback.Show(fxPos, "+75 Score", "+3 Fragments", Color.white);
                }
                break;
        }

        ScreenShake.AddTrauma(0.1f);
    }

    private static void RefreshActQuizSession(QuizData quiz)
    {
        if (quiz == null || string.IsNullOrEmpty(quiz.quizId)) return;
        if (!quiz.quizId.StartsWith("quiz_act", StringComparison.Ordinal)) return;

        int actIndex = ParseActIndex(quiz.quizId);
        if (actIndex < 0) return;

        var encountered = RunManager.Instance != null
            ? RunManager.Instance.EncounteredEnemyIds
            : MetaProgressSave.Data.unlockedCodex;

        GameDataLoader.EnsureLoaded();
        List<QuizQuestionData> pool = GameDataLoader.GetQuestionsForEncountered(actIndex, encountered);
        if (pool.Count == 0) return;

        var selected = new List<QuizQuestionData>();
        var indices = new List<int>();
        for (int i = 0; i < pool.Count; i++) indices.Add(i);
        var rng = new System.Random(ProceduralDungeonGenerator.CurrentRunSeed ^ quiz.quizId.GetHashCode());

        for (int i = indices.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (indices[i], indices[j]) = (indices[j], indices[i]);
        }

        for (int i = 0; i < indices.Count && selected.Count < 3; i++)
            selected.Add(pool[indices[i]]);

        while (selected.Count < 3)
            selected.Add(pool[rng.Next(pool.Count)]);

        Instance?.RegisterQuizSession(quiz.quizId, selected.ToArray());
    }

    private static int ParseActIndex(string quizId)
    {
        if (string.IsNullOrEmpty(quizId) || !quizId.StartsWith("quiz_act", StringComparison.Ordinal))
            return -1;

        int digitStart = "quiz_act".Length;
        if (quizId.Length <= digitStart) return -1;

        int end = digitStart;
        while (end < quizId.Length && char.IsDigit(quizId[end]))
            end++;

        if (end == digitStart) return -1;
        if (!int.TryParse(quizId.Substring(digitStart, end - digitStart), out int actNumber))
            return -1;

        return Mathf.Max(0, actNumber - 1);
    }

    private static string GetCorrectFeedback(int questionIndex, int totalQuestions)
    {
        int remaining = totalQuestions - (questionIndex + 1);
        return remaining switch
        {
            <= 0 => "Correct. Quiz complete!",
            1 => "Correct. One more to go.",
            _ => $"Correct. {remaining} more to go."
        };
    }
}
