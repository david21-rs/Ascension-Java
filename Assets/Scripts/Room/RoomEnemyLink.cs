
// Links a spawned enemy back to its room for clear detection.
using UnityEngine;

public class RoomEnemyLink : MonoBehaviour
{
    public Room OwnerRoom { get; private set; }
    public bool CountsForClearGate { get; private set; }

    public void Bind(Room room, bool countsForClearGate = false)
    {
        OwnerRoom = room;
        CountsForClearGate = countsForClearGate;
    }

    void OnDestroy()
    {
        if (OwnerRoom != null && !OwnerRoom.IsShuttingDown)
            OwnerRoom.NotifyEnemyRemoved(this);
    }
}
