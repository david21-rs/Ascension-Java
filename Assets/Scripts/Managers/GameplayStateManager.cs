using System;
using UnityEngine;

/// <summary>
/// Single source of truth for when the run is allowed to simulate (Hades-style).
/// Dialogue, game over, codex, and the opening intro all freeze gameplay.
/// </summary>
[DefaultExecutionOrder(-300)]
public class GameplayStateManager : MonoBehaviour
{
    public static GameplayStateManager Instance { get; private set; }

    public bool IsDialogueActive { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsCodexOpen { get; private set; }
    public bool IsDialogueLogOpen { get; private set; }
    public bool IsPauseMenuActive { get; private set; }
    public bool IsMainMenuActive { get; private set; }
    public bool IsInHub { get; private set; }
    public bool IsBoonChoiceActive { get; private set; }
    public bool HasRunBegun { get; private set; }
    public bool IsWorldPaused { get; private set; }

    public bool CanPlayerAct => !IsMainMenuActive && !IsPauseMenuActive
        && !IsDialogueActive && !IsGameOver && !IsCodexOpen && !IsDialogueLogOpen
        && !IsBoonChoiceActive && !IsWorldPaused && (IsInHub || HasRunBegun);
    public bool CanWorldSimulate => CanPlayerAct && !IsInHub && HasRunBegun;

    public event Action OnStateChanged;

    private PlayerMovement playerMovement;
    private Rigidbody playerRb;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CachePlayer();
    }

    void Start()
    {
        CachePlayer();
        // Run hasn't started until intro dialogue finishes (Hades: talk first, then move).
        HasRunBegun = false;
        RefreshPauseState();
    }

    public void CachePlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        playerMovement = player.GetComponent<PlayerMovement>();
        playerRb = player.GetComponent<Rigidbody>();
    }

    public void BeginRunIntro()
    {
        HasRunBegun = false;
        NotifyChanged();
    }

    public void EndRunIntro()
    {
        HasRunBegun = true;
        NotifyChanged();

        ProceduralDungeonGenerator generator = FindAnyObjectByType<ProceduralDungeonGenerator>();
        if (generator != null)
        {
            generator.ActivateFirstRoomTrigger();
            generator.TryStartFirstRoomIfNeeded();
        }
    }

    public void SetDialogueActive(bool active)
    {
        if (IsDialogueActive == active) return;
        IsDialogueActive = active;
        NotifyChanged();
    }

    public void SetGameOver(bool active)
    {
        if (IsGameOver == active) return;
        IsGameOver = active;
        NotifyChanged();
    }

    public void SetCodexOpen(bool open)
    {
        if (IsCodexOpen == open) return;
        IsCodexOpen = open;
        NotifyChanged();
    }

    public void SetDialogueLogOpen(bool open)
    {
        if (IsDialogueLogOpen == open) return;
        IsDialogueLogOpen = open;
        NotifyChanged();
    }

    public void SetPauseMenuActive(bool active)
    {
        if (IsPauseMenuActive == active) return;
        IsPauseMenuActive = active;
        NotifyChanged();
    }

    public void SetMainMenuActive(bool active)
    {
        if (IsMainMenuActive == active) return;
        IsMainMenuActive = active;
        if (active)
            HasRunBegun = false;
        NotifyChanged();
    }

    public void SetInHub(bool inHub)
    {
        if (IsInHub == inHub) return;
        IsInHub = inHub;
        if (inHub)
            HasRunBegun = true;
        NotifyChanged();
    }

    public void SetBoonChoiceActive(bool active)
    {
        if (IsBoonChoiceActive == active) return;
        IsBoonChoiceActive = active;
        NotifyChanged();
    }

    public void ClearWorldPause()
    {
        if (!IsWorldPaused) return;
        IsWorldPaused = false;
        NotifyChanged();
    }

    public static void ForceClearWorldPause()
    {
        Instance?.ClearWorldPause();
    }

    public void SetWorldPaused(bool paused)
    {
        if (IsWorldPaused == paused) return;
        IsWorldPaused = paused;
        NotifyChanged();
    }

    private void NotifyChanged()
    {
        RefreshPauseState();
        OnStateChanged?.Invoke();
    }

    private void RefreshPauseState()
    {
        bool paused = IsMainMenuActive || IsPauseMenuActive || !HasRunBegun
            || IsDialogueActive || IsGameOver || IsCodexOpen || IsDialogueLogOpen || IsBoonChoiceActive;
        Time.timeScale = paused ? 0f : 1f;

        if (playerMovement != null)
            playerMovement.SetInputLocked(!CanPlayerAct);

        if (playerRb != null && paused)
            playerRb.linearVelocity = new Vector3(0f, playerRb.linearVelocity.y, 0f);
    }

    public static bool CanSimulate()
    {
        return Instance != null && Instance.CanWorldSimulate;
    }

    // Bosses continue during Stop the World; worldPaused freezes player/enemies but not bosses.
    public static bool CanBossSimulate()
    {
        if (Instance == null) return false;
        if (Instance.IsMainMenuActive || Instance.IsGameOver || !Instance.HasRunBegun) return false;
        if (Instance.IsInHub) return false;
        return true;
    }

    public static bool CanControlPlayer()
    {
        return Instance != null && Instance.CanPlayerAct;
    }
}
