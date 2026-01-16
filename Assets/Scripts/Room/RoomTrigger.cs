using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [SerializeField] private Room room;
    
    void Start()
    {
        // Auto-find the Room script on the parent if we forgot to assign it
        if (room == null)
        {
            room = GetComponentInParent<Room>();
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        // Only activate if the Player enters
        if (other.CompareTag("Player"))
        {
            if (room != null)
            {
                room.StartRoom();
                // Destroy trigger so it doesn't activate twice
                Destroy(gameObject); 
            }
        }
    }
}