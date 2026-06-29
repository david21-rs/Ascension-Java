// Opens the hub terminal UI and runs selected minigames.
using System.Collections;
using UnityEngine;

public class JavaMinigameManager : MonoBehaviour
{
    public static JavaMinigameManager Instance { get; private set; }

    private JavaMinigameUI minigameUI;
    private bool isPlaying;
    private bool cancelRequested;

    public bool IsPlaying => isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        minigameUI = gameObject.AddComponent<JavaMinigameUI>();
        minigameUI.BuildIfMissing();
    }

    public void OpenTerminal()
    {
        if (isPlaying) return;

        isPlaying = true;
        cancelRequested = false;
        minigameUI.ShowPicker(StartChallenge);
    }

    public void CloseSession()
    {
        cancelRequested = true;
        StopAllCoroutines();
        minigameUI.Hide();
        EndSession();
    }

    public void CancelCurrentChallenge()
    {
        if (!isPlaying) return;
        cancelRequested = true;
    }

    public void ForceResetSession()
    {
        CloseSession();
    }

    public void StartChallenge(string challengeId)
    {
        if (!isPlaying || cancelRequested || string.IsNullOrEmpty(challengeId)) return;

        JavaMinigameChallenge challenge = JavaMinigameLibrary.GetById(challengeId);
        if (challenge == null) return;

        if (MetaProgressSave.IsMinigameCompleted(challengeId))
        {
            CombatTextManager.Show(Vector3.up * 2f,
                "Already mastered. Try another challenge.", Color.gray, CombatTextType.Heal);
            return;
        }

        StartCoroutine(PlayChallenge(challenge));
    }

    private IEnumerator PlayChallenge(JavaMinigameChallenge challenge)
    {
        cancelRequested = false;
        GameplayStateManager.Instance?.SetDialogueActive(true);

        bool finished = false;
        bool correct = false;

        minigameUI.ShowChallenge(challenge, wasCorrect =>
        {
            correct = wasCorrect;
            finished = true;
        });

        while (!finished && !cancelRequested)
            yield return null;

        if (cancelRequested)
        {
            minigameUI.Hide();
            EndSession();
            yield break;
        }

        minigameUI.Hide();
        GameplayStateManager.Instance?.SetDialogueActive(false);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector3 fxPos = player != null ? player.transform.position + Vector3.up * 2f : Vector3.up * 2f;

        if (correct)
        {
            MetaProgressSave.CompleteMinigame(challenge.id, challenge.grantsSecretProgress);
            MetaProgressSave.AddLifetimeFragments(challenge.fragmentReward);

            RewardFeedback.Show(fxPos,
                $"+{challenge.fragmentReward} Fragments",
                challenge.grantsSecretProgress ? "Secret weapon progress" : "Compiler's Crucible",
                new Color(0.45f, 0.95f, 1f));

            if (challenge.grantsSecretProgress && MetaProgressSave.TryUnlockSecretWeapon())
            {
                yield return new WaitForSecondsRealtime(0.6f);
                if (cancelRequested)
                {
                    EndSession();
                    yield break;
                }

                RewardFeedback.Show(fxPos + Vector3.up * 0.5f,
                    "VOLATILE EDGE UNLOCKED",
                    "Secret weapon forged",
                    new Color(0.55f, 0.95f, 1f));
                RefreshPlayerWeapons();
            }

            ScreenShake.AddTrauma(0.1f);
        }
        else
        {
            CombatTextManager.Show(fxPos, challenge.failFeedback, new Color(1f, 0.55f, 0.45f), CombatTextType.EnemyAttack);
        }

        yield return new WaitForSecondsRealtime(correct ? 1.8f : 1.2f);

        if (cancelRequested)
        {
            EndSession();
            yield break;
        }

        minigameUI.ShowPicker(StartChallenge);
    }

    private void EndSession()
    {
        cancelRequested = false;
        isPlaying = false;
        GameplayStateManager.Instance?.SetDialogueActive(false);
    }

    private static void RefreshPlayerWeapons()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        player.GetComponent<WeaponController>()?.ApplySavedLoadout();
    }
}
