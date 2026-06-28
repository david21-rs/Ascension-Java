using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GameFlowSoftLockPlayModeTests
{
    [UnityTest]
    public IEnumerator GameFlowManager_ReturnToMainMenu_ClearsOverlayLocks()
    {
        GameObject flowGo = new GameObject("GameFlowManager");
        GameFlowManager flow = flowGo.AddComponent<GameFlowManager>();
        GameObject quizGo = new GameObject("QuizManager");
        QuizManager quiz = quizGo.AddComponent<QuizManager>();
        GameObject miniGo = new GameObject("JavaMinigameManager");
        JavaMinigameManager mini = miniGo.AddComponent<JavaMinigameManager>();
        SyntaxRealmTestHelpers.EnsureGameplayState();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        mini.OpenTerminal();
        quiz.RegisterRuntimeQuiz(GameContentFactory.CreateDefaultDatabase().GetQuiz("quiz_nullpointer"));
        quiz.StartQuizFromNpc("quiz_nullpointer", null);
        yield return SyntaxRealmTestHelpers.WaitFrames(2);

        flow.ReturnToMainMenu();
        yield return SyntaxRealmTestHelpers.WaitFrames(2);

        Assert.IsFalse(quiz.IsPlaying);
        Assert.IsFalse(mini.IsPlaying);
        Assert.IsTrue(GameplayStateManager.Instance.IsMainMenuActive);
        Assert.IsFalse(GameplayStateManager.Instance.IsDialogueActive);

        Object.Destroy(flowGo);
        Object.Destroy(quizGo);
        Object.Destroy(miniGo);
    }
}
