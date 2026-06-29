// Flat percentage reduction on incoming damage.
using UnityEngine;

[CreateAssetMenu(fileName = "ImmutablePlateEffect", menuName = "Syntax Realm/Effects/Immutable Plate")]
public class ImmutablePlateEffect : ItemEffect
{
    [SerializeField] private float damageReduction = 0.12f;

    public override float ModifyIncomingDamage(PlayerInventory inventory, float damage)
    {
        return damage * (1f - damageReduction);
    }
}
