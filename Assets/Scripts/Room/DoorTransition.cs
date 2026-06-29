// Moves the player into the next room when they walk through a cleared door.

using UnityEngine;

public class DoorTransition : MonoBehaviour
{
    private const float TransitionCooldown = 0.75f;

    [Header("Transition Settings")]
    [SerializeField] private Transform targetSpawnPoint; 
    [SerializeField] private Room targetRoom;            
    
    [Header("Debug")]
    [SerializeField] private Room currentRoom;

    private static float lastTransitionTime;

    private void Start()
    {
        if (currentRoom == null)
            currentRoom = GetComponentInParent<Room>();

        if (currentRoom != null)
        {
            Debug.Log($"✅ Door '{name}' successfully linked to Room: {currentRoom.name}");
        }
        else
        {
            Debug.LogWarning($"Door '{name}' has no linked Room and will be ignored.");
        }
    }

    void OnTriggerEnter(Collider other) => TryTransition(other);

    void OnTriggerStay(Collider other) => TryTransition(other);

    private void TryTransition(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (currentRoom == null)
            return;

        if (!GameplayStateManager.CanSimulate())
            return;

        if (!currentRoom.IsRoomCleared || currentRoom.HasActiveThreats())
            return;

        if (Time.time - lastTransitionTime < TransitionCooldown)
            return;

        TeleportPlayer(other);
    }

    public void Configure(Room sourceRoom, Room nextRoom, Transform nextSpawnPoint)
    {
        currentRoom = sourceRoom;
        targetRoom = nextRoom;
        targetSpawnPoint = nextSpawnPoint;
    }

    private void TeleportPlayer(Collider player)
    {
        if (targetSpawnPoint == null)
        {
            Debug.LogWarning($"Door '{name}' has no target spawn point.");
            return;
        }

        Rigidbody rb = player.attachedRigidbody;
        if (rb != null)
            rb.linearVelocity = Vector3.zero;

        lastTransitionTime = Time.time;
        player.transform.position = targetSpawnPoint.position;
        PlayerFloorSnap.Snap(player.transform);

        PlayerGroundLock groundLock = player.GetComponent<PlayerGroundLock>();
        groundLock?.ForceSnapNow();

        if (rb != null)
        {
            rb.position = player.transform.position;
            rb.linearVelocity = Vector3.zero;
        }

        player.GetComponent<PlayerProceduralAnim>()?.ResetPoseImmediate();

        if (targetRoom != null && GameplayStateManager.CanSimulate())
            targetRoom.StartRoom();
    }
}