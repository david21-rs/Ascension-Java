// Starts a room encounter when the player enters its trigger volume.
using System.Collections;
using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [SerializeField] private Room room;

    public void AssignRoom(Room assignedRoom)
    {
        room = assignedRoom;
    }

    void Start()
    {
        if (room == null)
            room = GetComponentInParent<Room>();
    }

    void OnEnable()
    {
        StartCoroutine(TryStartRoomIfPlayerInside());
    }

    void OnTriggerEnter(Collider other) => TryStartRoom(other);

    void OnTriggerStay(Collider other) => TryStartRoom(other);

    private IEnumerator TryStartRoomIfPlayerInside()
    {
        yield return new WaitForFixedUpdate();

        if (room == null)
            yield break;

        Collider trigger = GetComponent<Collider>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (trigger == null || player == null)
            yield break;

        Collider playerCollider = player.GetComponent<Collider>();
        if (playerCollider != null && trigger.bounds.Intersects(playerCollider.bounds))
            TryStartRoom(playerCollider);
    }

    private void TryStartRoom(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!GameplayStateManager.CanSimulate())
            return;

        if (room != null)
        {
            room.StartRoom();
            Destroy(gameObject);
        }
    }
}
