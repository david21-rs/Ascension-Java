// Generic E-to-talk interaction pulling lines from NpcDialoguePools.
using UnityEngine;
using UnityEngine.InputSystem;

public class NPCInteractable : MonoBehaviour
{
    [SerializeField] private string npcId = "gosling";
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private string npcName = "James Gosling";
    [SerializeField] private Color promptColor = new Color(0.6f, 0.85f, 1f);

    private Transform player;
    private bool playerInRange;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    public void Configure(string id, string displayName, Color? color = null)
    {
        npcId = id;
        npcName = displayName;
        if (color.HasValue) promptColor = color.Value;
    }

    void Update()
    {
        if (player == null) return;
        if (!GameplayStateManager.CanControlPlayer()) return;

        playerInRange = Vector3.Distance(transform.position, player.position) <= interactRange;

        if (playerInRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            PlayNextDialogue();
    }

    private void PlayNextDialogue()
    {
        if (DialogueRunner.Instance == null || DialogueRunner.Instance.IsPlaying) return;

        DialogueSequence bossSeq = NpcDialoguePools.TryGetBossDialogue(npcId, npcName);
        if (bossSeq != null)
        {
            DialogueRunner.Instance.PlaySequence(bossSeq);
            return;
        }

        DialogueSequence seq = NpcDialoguePools.GetNextSequence(npcId, npcName);
        if (seq != null)
            DialogueRunner.Instance.PlaySequence(seq);
    }

    void OnGUI()
    {
        if (!playerInRange || !GameplayStateManager.CanControlPlayer()) return;
        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsPlaying) return;

        Vector3 screenPos = Camera.main != null
            ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f)
            : Vector3.zero;

        if (screenPos.z < 0) return;

        GUI.color = promptColor;
        GUI.Label(new Rect(screenPos.x - 80f, Screen.height - screenPos.y, 200f, 30f), $"[E] Talk to {npcName}");
        GUI.color = Color.white;
    }
}
