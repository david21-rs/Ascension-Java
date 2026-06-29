
// Clears transient run UI/state on death, win, or hub return while keeping meta progress.
using UnityEngine;

public static class RunStateCleanup
{
    public static void ClearCombatUI()
    {
        BossHealthBar.Hide();
        QuizManager.Instance?.AbortSession();
        BoonChoiceUI.Instance?.Hide();
        GameplayStateManager.ForceClearWorldPause();
    }

    public static void ClearTransientRunState()
    {
        ClearCombatUI();
        DialogueRunner.Instance?.Abort();
        GameplayStateManager.Instance?.SetGameOver(false);
        GameplayStateManager.Instance?.SetDialogueActive(false);
        GameplayStateManager.Instance?.SetBoonChoiceActive(false);
    }
}
