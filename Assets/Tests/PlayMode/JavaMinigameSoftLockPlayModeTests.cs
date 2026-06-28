using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class JavaMinigameSoftLockPlayModeTests
{
    [UnitySetUp]
    public IEnumerator SetUp()
    {
        SyntaxRealmTestHelpers.PrepareDungeonRunState();
        Time.timeScale = 1f;
        yield return SyntaxRealmTestHelpers.WaitFrames(1);
    }

    [UnityTest]
    public IEnumerator Minigame_CloseSession_ClearsPlayingState()
    {
        GameObject go = new GameObject("JavaMinigameManager");
        JavaMinigameManager manager = go.AddComponent<JavaMinigameManager>();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        manager.OpenTerminal();
        Assert.IsTrue(manager.IsPlaying);

        manager.CloseSession();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        Assert.IsFalse(manager.IsPlaying);
        Assert.IsFalse(GameplayStateManager.Instance.IsDialogueActive);

        Object.Destroy(go);
    }

    [UnityTest]
    public IEnumerator Minigame_CancelDuringChallenge_DoesNotSoftLock()
    {
        GameObject go = new GameObject("JavaMinigameManager");
        JavaMinigameManager manager = go.AddComponent<JavaMinigameManager>();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        manager.OpenTerminal();
        manager.StartChallenge(JavaMinigameLibrary.All[0].id);
        yield return SyntaxRealmTestHelpers.WaitFrames(2);

        manager.CancelCurrentChallenge();
        yield return SyntaxRealmTestHelpers.WaitFrames(3);

        Assert.IsFalse(manager.IsPlaying,
            "Cancel should end session without leaving isPlaying true");
        Assert.IsFalse(GameplayStateManager.Instance.IsDialogueActive);

        Object.Destroy(go);
    }

    [UnityTest]
    public IEnumerator Minigame_ForceReset_IsIdempotent()
    {
        GameObject go = new GameObject("JavaMinigameManager");
        JavaMinigameManager manager = go.AddComponent<JavaMinigameManager>();
        yield return SyntaxRealmTestHelpers.WaitFrames(1);

        manager.ForceResetSession();
        manager.ForceResetSession();
        yield return null;

        Assert.IsFalse(manager.IsPlaying);
        Object.Destroy(go);
    }
}
