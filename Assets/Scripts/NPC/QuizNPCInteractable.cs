// Dungeon NPC that starts a linked quiz when the player is in range.
using UnityEngine;
using UnityEngine.InputSystem;

public class QuizNPCInteractable : MonoBehaviour
{
    [SerializeField] private string quizId;
    [SerializeField] private float interactRange = 4f;
    [SerializeField] private string npcName = "Barbara Liskov";

    private Transform player;
    private bool playerInRange;
    private QuizRoom quizRoom;

    public void Configure(string id, QuizRoom room, string displayName = "Barbara Liskov")
    {
        quizId = id;
        quizRoom = room;
        npcName = displayName;
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null || string.IsNullOrEmpty(quizId)) return;
        if (!GameplayStateManager.CanControlPlayer()) return;
        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying) return;

        playerInRange = Vector3.Distance(transform.position, player.position) <= interactRange;

        if (playerInRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            QuizManager.Instance?.StartQuizFromNpc(quizId, quizRoom);

        if (playerInRange && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            QuizManager.Instance?.SkipQuizRoom(quizRoom);
    }

    void OnGUI()
    {
        if (!playerInRange || !GameplayStateManager.CanControlPlayer()) return;
        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying) return;

        Vector3 screenPos = Camera.main != null
            ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.2f)
            : Vector3.zero;

        if (screenPos.z < 0) return;

        GUI.color = new Color(0.85f, 0.65f, 1f);
        GUI.Label(new Rect(screenPos.x - 90f, Screen.height - screenPos.y, 220f, 30f), $"[E] Quiz with {npcName}");
        GUI.Label(new Rect(screenPos.x - 90f, Screen.height - screenPos.y + 22f, 220f, 30f), "[Esc] Skip quiz");
        GUI.color = Color.white;
    }
}
