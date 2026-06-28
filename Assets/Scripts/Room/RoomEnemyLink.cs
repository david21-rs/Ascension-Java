using UnityEngine;

/// <summary>
/// Tracks which combat room spawned this enemy so room-clear logic stays accurate
/// (splits, clones, and delayed destroys included).
/// </summary>
public class RoomEnemyLink : MonoBehaviour
{
    public Room OwnerRoom { get; private set; }

    public void Bind(Room room)
    {
        OwnerRoom = room;
    }

    void OnDestroy()
    {
        if (OwnerRoom != null && !OwnerRoom.IsShuttingDown)
            OwnerRoom.NotifyEnemyRemoved(this);
    }
}
