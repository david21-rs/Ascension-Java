// Hub NPC that starts a practice quiz when the player presses Q.
using UnityEngine;
using UnityEngine.InputSystem;

public class HubPracticeNpc : MonoBehaviour
{
    private Transform player;
    private bool inRange;
    private NPCInteractable interactable;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
        interactable = GetComponent<NPCInteractable>();
    }

    void Update()
    {
        if (player == null) return;
        if (!HubManager.Instance || !HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;
        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying) return;

        inRange = Vector3.Distance(transform.position, player.position) <= 3.5f;

        if (inRange && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
            QuizManager.Instance?.StartPracticeQuiz();
    }

    void OnGUI()
    {
        if (!inRange || !HubManager.Instance || !HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;

        Vector3 screenPos = Camera.main != null
            ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.4f)
            : Vector3.zero;

        if (screenPos.z < 0) return;

        int discovered = MetaProgressSave.Data.discoveredQuizzes.Count;
        GUI.color = new Color(0.85f, 0.65f, 1f);
        GUI.Label(new Rect(screenPos.x - 110f, Screen.height - screenPos.y + 18f, 260f, 30f),
            discovered > 0 ? "[Q] Choose a practice quiz" : "[Q] No quizzes discovered yet");
        GUI.Label(new Rect(screenPos.x - 110f, Screen.height - screenPos.y + 40f, 260f, 30f),
            "[C] Codex (X to close) | [Y] Switch weapon");
        GUI.color = Color.white;
    }
}
