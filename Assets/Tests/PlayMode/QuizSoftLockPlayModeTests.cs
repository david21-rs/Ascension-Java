using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class QuizSoftLockPlayModeTests
{
    static QuizData CreateTestQuiz()
    {
        QuizData quiz = ScriptableObject.CreateInstance<QuizData>();
        quiz.quizId = "quiz_test_abort";
        quiz.question = "Test question?";
        quiz.options = new[] { "A", "B", "C", "D" };
        quiz.correctIndex = 0;
        quiz.correctFeedback = "ok";
        quiz.wrongFeedback = "no";
        return quiz;
    }

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SyntaxRealmTestHelpers.PrepareDungeonRunState();
        Time.timeScale = 1f;
        yield return SyntaxRealmTestHelpers.WaitFrames(1);
    }

    [UnityTest]
    public IEnumerator QuizManager_AbortSession_RestoresGameplayState()
    {
        GameObject go = new GameObject("QuizManager");
        QuizManager manager = go.AddComponent<QuizManager>();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        QuizData quiz = GameContentFactory.CreateDefaultDatabase().GetQuiz("quiz_nullpointer");
        Assert.IsNotNull(quiz, "Default database should include quiz_nullpointer");
        manager.RegisterRuntimeQuiz(quiz);
        manager.StartQuizFromNpc("quiz_nullpointer", null);
        yield return SyntaxRealmTestHelpers.WaitFrames(2);

        Assert.IsTrue(manager.IsPlaying);
        manager.AbortSession();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        Assert.IsFalse(manager.IsPlaying);
        Assert.IsFalse(GameplayStateManager.Instance.IsDialogueActive,
            "Abort should clear dialogue lock");
        Assert.IsTrue(Time.timeScale > 0f, "Time should not stay frozen after abort");

        Object.Destroy(go);
    }

    [UnityTest]
    public IEnumerator QuizUI_Hide_CompletesPendingCallback()
    {
        GameObject go = new GameObject("QuizUI");
        QuizUI ui = go.AddComponent<QuizUI>();
        ui.BuildIfMissing();
        yield return null;

        bool finished = false;
        QuizData quiz = CreateTestQuiz();
        ui.ShowQuiz(quiz, _ => finished = true, showRewards: false);
        yield return null;

        ui.Hide();
        Assert.IsTrue(finished, "Hide must invoke pending callback to avoid coroutine soft lock");
        Assert.IsFalse(ui.IsVisible);

        Object.Destroy(go);
    }

    [UnityTest]
    public IEnumerator QuizManager_ResetSession_ClearsPlayingFlag()
    {
        GameObject go = new GameObject("QuizManager");
        QuizManager manager = go.AddComponent<QuizManager>();
        yield return null;

        manager.AbortSession();
        manager.ResetSession();
        yield return null;

        Assert.IsFalse(manager.IsPlaying);
        Object.Destroy(go);
    }
}
