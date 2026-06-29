// Opens the fragment upgrade shop at the hub forge.
using UnityEngine;
using UnityEngine.InputSystem;

public class HubForgeInteractable : MonoBehaviour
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
        if (player == null || !HubManager.Instance || !HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;

        inRange = Vector3.Distance(transform.position, player.position) <= 3.5f;
        if (inRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            HubUpgradeShop.Instance?.Toggle();
    }

    void OnGUI()
    {
        if (!inRange || !HubManager.Instance || !HubManager.Instance.IsPlayerInHub) return;
        if (!GameplayStateManager.CanControlPlayer()) return;

        Vector3 screenPos = Camera.main != null
            ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.2f)
            : Vector3.zero;
        if (screenPos.z < 0) return;

        GUI.color = new Color(1f, 0.75f, 0.4f);
        GUI.Label(new Rect(screenPos.x - 100f, Screen.height - screenPos.y, 220f, 24f),
            "[E] Fragment Forge (permanent upgrades)");
        GUI.color = Color.white;
    }
}
