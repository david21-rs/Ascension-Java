using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GameplayStatePlayModeTests
{
    [UnityTest]
    public IEnumerator OverlayFlags_BlockPlayerAction()
    {
        GameplayStateManager gsm = SyntaxRealmTestHelpers.EnsureGameplayState();
        gsm.SetMainMenuActive(false);
        gsm.SetInHub(true);
        yield return null;

        Assert.IsTrue(gsm.CanPlayerAct);

        gsm.SetCodexOpen(true);
        yield return null;
        Assert.IsFalse(gsm.CanPlayerAct);

        gsm.SetCodexOpen(false);
        gsm.SetDialogueLogOpen(true);
        yield return null;
        Assert.IsFalse(gsm.CanPlayerAct);

        gsm.SetDialogueLogOpen(false);
        gsm.SetDialogueActive(true);
        yield return null;
        Assert.IsFalse(gsm.CanPlayerAct);
        Assert.AreEqual(0f, Time.timeScale, "Dialogue should freeze time");

        gsm.SetDialogueActive(false);
        yield return null;
        Assert.IsTrue(gsm.CanPlayerAct);
        Assert.AreEqual(1f, Time.timeScale);
    }

    [UnityTest]
    public IEnumerator MainMenuReturn_ClearsRunState()
    {
        GameplayStateManager gsm = SyntaxRealmTestHelpers.EnsureGameplayState();
        gsm.SetInHub(true);
        gsm.SetMainMenuActive(true);
        yield return null;

        Assert.IsFalse(gsm.HasRunBegun);
        Assert.IsFalse(gsm.CanPlayerAct);
    }

    [UnityTest]
    public IEnumerator WorldPause_CanBeForceCleared()
    {
        GameplayStateManager gsm = SyntaxRealmTestHelpers.EnsureGameplayState();
        gsm.SetMainMenuActive(false);
        gsm.EndRunIntro();
        gsm.SetWorldPaused(true);
        yield return null;

        GameplayStateManager.ForceClearWorldPause();
        yield return null;
        Assert.IsFalse(gsm.IsWorldPaused);
    }
}
