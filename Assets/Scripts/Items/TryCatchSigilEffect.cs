// Once per room, prevents a fatal hit and leaves the player at 1 HP.
using UnityEngine;

[CreateAssetMenu(fileName = "TryCatchSigilEffect", menuName = "Syntax Realm/Effects/Try-Catch Sigil")]
public class TryCatchSigilEffect : ItemEffect
{
    private bool consumedThisRoom;

    public override void OnRoomEnter(PlayerInventory inventory)
    {
        consumedThisRoom = false;
    }

    public override bool OnWouldDie(PlayerInventory inventory)
    {
        if (consumedThisRoom) return false;
        consumedThisRoom = true;
        inventory.ForceSurvive();
        CombatTextManager.Show(inventory.transform.position + Vector3.up * 2f, "CAUGHT!", new Color(0.3f, 0.8f, 1f));
        return true;
    }
}
