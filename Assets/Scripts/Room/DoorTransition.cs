using UnityEngine;

public class DoorTransition : MonoBehaviour
{
    [Header("Transition Settings")]
    [SerializeField] private Transform targetSpawnPoint; 
    [SerializeField] private Room targetRoom;            
    
    [Header("Debug")]
    [SerializeField] private Room currentRoom; // Visible in Inspector for debugging

    private void Start()
    {
        // 1. Auto-Find Strategy
        if (currentRoom == null)
        {
            currentRoom = GetComponentInParent<Room>();
        }

        // 2. Verification
        if (currentRoom != null)
        {
            Debug.Log($"✅ Door '{name}' successfully linked to Room: {currentRoom.name}");
        }
        else
        {
            Debug.LogError($"❌ CRITICAL: Door '{name}' cannot find a 'Room' script on parent '{transform.parent.name}'!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // SAFETY LOCK: If we don't know what room we are in, DO NOT OPEN.
            if (currentRoom == null)
            {
                Debug.LogError($"⛔ TELEPORT FAILED: This door is inside '{transform.parent.name}', but that object has no 'Room' script!");
                return;
            }

            // LOGIC LOCK: If enemies are alive, DO NOT OPEN.
            if (!currentRoom.IsRoomCleared)
            {
                Debug.Log("⛔ ACCESS DENIED: Room is not cleared yet.");
                return; 
            }

            // If we get here, it is safe to teleport
            TeleportPlayer(other);
        }
    }

    private void TeleportPlayer(Collider player)
    {
        player.transform.position = targetSpawnPoint.position;
            
        if (targetRoom != null)
        {
            targetRoom.StartRoom();
        }
    }
}