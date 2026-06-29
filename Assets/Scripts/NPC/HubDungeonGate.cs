// Shows the enter prompt and starts a dungeon run from the hub.
using UnityEngine;
using UnityEngine.InputSystem;

public class HubDungeonGate : MonoBehaviour
{
    void OnGUI()
    {
        if (HubManager.Instance == null) return;

        if (HubManager.Instance.IsEnteringDungeon || ProceduralDungeonGenerator.IsBusy)
        {
            GUI.color = new Color(0.7f, 0.95f, 1f);
            GUI.Label(new Rect(Screen.width * 0.5f - 160f, Screen.height * 0.5f, 320f, 30f),
                "Generating dungeon...");
            GUI.color = Color.white;
            return;
        }

        if (!HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;
        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsPlaying) return;

        Vector3 worldPos = transform.position + Vector3.up * 2.5f;
        Vector3 screenPos = Camera.main != null
            ? Camera.main.WorldToScreenPoint(worldPos)
            : Vector3.zero;

        if (screenPos.z < 0) return;

        GUI.color = new Color(0.5f, 1f, 0.65f);
        GUI.Label(new Rect(screenPos.x - 100f, Screen.height - screenPos.y, 220f, 30f), "[E] Enter the Syntax Realm");
        GUI.color = Color.white;
    }

    void Update()
    {
        if (!HubManager.Instance || !HubManager.Instance.IsPlayerInHub) return;
        if (HubManager.Instance.IsEnteringDungeon || ProceduralDungeonGenerator.IsBusy) return;
        if (!GameplayStateManager.CanControlPlayer()) return;
        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsPlaying) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Vector3 closest = col.ClosestPoint(player.transform.position);
        if (Vector3.Distance(closest, player.transform.position) > 3f) return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            HubManager.Instance.BeginDungeonRun();
    }
}
