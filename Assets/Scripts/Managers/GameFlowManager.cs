// Handles main menu, hub, and dungeon run start flow.
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance { get; private set; }

    [SerializeField] private bool skipMainMenuInEditor;

    private bool runStarted;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        EnvironmentController.Apply();
        MetaProgressSave.LoadOrCreate();

        if (skipMainMenuInEditor && Application.isEditor)
        {
            StartRun();
            return;
        }

        GameplayStateManager.Instance?.SetMainMenuActive(true);
        MainMenuUI.Instance?.Show();
        AudioManager.Instance?.PlayMusic(MusicTrack.MainMenu);
    }

    public void StartRun()
    {
        if (runStarted) return;
        runStarted = true;

        MainMenuUI.Instance?.Hide();
        GameplayStateManager.Instance?.SetMainMenuActive(false);
        AudioManager.Instance?.PlayMusic(MusicTrack.Hub);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerVisualBuilder.Build(player);
            player.GetComponent<PlayerProceduralAnim>()?.RefreshRig();
            player.GetComponent<WeaponController>()?.RefreshEquippedVisual();
            Health health = player.GetComponent<Health>();
            health?.ApplyMetaBonuses();
            health?.ResetToFull();
            if (player.GetComponent<PlayerHudUI>() == null)
                player.AddComponent<PlayerHudUI>();
            player.GetComponent<PlayerMovement>()?.SetInputLocked(false);
        }

        GameCameraSetup.EnsureFollowCamera();

        if (HubManager.Instance == null)
            new GameObject("HubManager").AddComponent<HubManager>();

        if (HubManager.Instance == null)
        {
            Debug.LogError("HubManager failed to initialize.");
            return;
        }

        HubManager.Instance.BuildHubIfNeeded();
        if (player != null)
            HubManager.Instance.EnterHub(player.transform, fromDeath: false);
    }

    public void ReturnToMainMenu()
    {
        runStarted = false;
        PauseMenuUI.Instance?.Hide();

        ProceduralDungeonGenerator generator = FindAnyObjectByType<ProceduralDungeonGenerator>();
        generator?.ClearRun();

        DialogueTriggerManager triggers = FindAnyObjectByType<DialogueTriggerManager>();
        triggers?.ResetSession();
        QuizManager.Instance?.ResetSession();
        JavaMinigameManager.Instance?.ForceResetSession();
        RunStateCleanup.ClearTransientRunState();
        HubUpgradeShop.Instance?.Hide();
        QuizPickerUI.Instance?.Hide();

        GameplayStateManager.Instance?.SetGameOver(false);
        GameplayStateManager.Instance?.SetDialogueActive(false);
        GameplayStateManager.Instance?.SetDialogueLogOpen(false);
        GameplayStateManager.Instance?.SetBoonChoiceActive(false);
        GameplayStateManager.Instance?.SetCodexOpen(false);
        GameplayStateManager.Instance?.SetInHub(false);
        GameplayStateManager.Instance?.SetMainMenuActive(true);
        GameplayStateManager.Instance?.SetPauseMenuActive(false);
        MainMenuUI.Instance?.Show();
        AudioManager.Instance?.PlayMusic(MusicTrack.MainMenu);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Health health = player.GetComponent<Health>();
            health?.ResetToFull();

            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            movement?.SetInputLocked(true);
        }
    }
}
