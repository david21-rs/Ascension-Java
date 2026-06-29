// Hub terminal that opens the Java minigame when the player presses E.
using UnityEngine;
using UnityEngine.InputSystem;

public class HubCodeTerminalInteractable : MonoBehaviour
{
    private Transform player;
    private bool inRange;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null || HubManager.Instance == null || !HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;
        if (JavaMinigameManager.Instance != null && JavaMinigameManager.Instance.IsPlaying) return;

        inRange = Vector3.Distance(transform.position, player.position) <= 3.5f;
        if (inRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            JavaMinigameManager.Instance?.OpenTerminal();
    }

    void OnGUI()
    {
        if (!inRange || HubManager.Instance == null || !HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;

        Vector3 screenPos = Camera.main != null
            ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.2f)
            : Vector3.zero;
        if (screenPos.z < 0) return;

        GUI.color = new Color(0.45f, 0.95f, 1f);
        GUI.Label(new Rect(screenPos.x - 110f, Screen.height - screenPos.y, 240f, 24f),
            "[E] Compiler's Crucible (Java drills)");
        GUI.color = Color.white;
    }
}
