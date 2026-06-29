// Base class for passive and triggered item behaviors.
using UnityEngine;

public abstract class ItemEffect : ScriptableObject
{
    public virtual void OnAcquire(PlayerInventory inventory) { }
    public virtual void OnTick(PlayerInventory inventory, float deltaTime) { }
    public virtual void OnHit(PlayerInventory inventory, IDamageable target, Vector3 hitPosition) { }
    public virtual bool OnWouldDie(PlayerInventory inventory) => false;
    public virtual void OnRoomEnter(PlayerInventory inventory) { }
    public virtual float ModifyDamage(PlayerInventory inventory, float damage) => damage;
    public virtual float ModifyIncomingDamage(PlayerInventory inventory, float damage) => damage;
    public virtual bool GrantsExtendedReach(PlayerInventory inventory) => false;
}
