using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class AudioManagerPlayModeTests
{
    [UnityTest]
    public IEnumerator AudioManager_SwitchesMusicTracksWithoutCrash()
    {
        AudioManager audio = SyntaxRealmTestHelpers.EnsureAudio();
        yield return null;

        LogAssert.NoUnexpectedReceived();
        audio.PlayMusic(MusicTrack.MainMenu);
        yield return null;
        audio.PlayMusic(MusicTrack.Hub);
        yield return null;
        audio.PlayMusic(MusicTrack.Dungeon);
        yield return null;
        audio.PlayMusic(MusicTrack.Boss);
        yield return null;
        audio.PlayMusic(MusicTrack.Dungeon);
        yield return null;

        audio.PlayPlayerHit();
        audio.PlayEnemyHit();
        audio.PlayEnemyDeath();
        audio.PlayBossPhase();
        audio.PlayQuizCorrect();
        audio.PlayQuizWrong();
        audio.PlayRoomClear();
        audio.PlayUiClick();
        yield return null;

        Assert.Pass("All audio hooks executed without error");
    }

    [UnityTest]
    public IEnumerator AudioManager_SetMasterVolume_DoesNotCrash()
    {
        AudioManager audio = SyntaxRealmTestHelpers.EnsureAudio();
        audio.SetMasterVolume(0.5f);
        audio.PlayMusic(MusicTrack.Hub, forceRestart: true);
        yield return null;
        Assert.Pass("Volume change ok");
    }
}
