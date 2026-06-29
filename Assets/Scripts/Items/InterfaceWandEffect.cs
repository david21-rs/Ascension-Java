// Bonus damage when health drops below a threshold.
using UnityEngine;

[CreateAssetMenu(fileName = "InterfaceWandEffect", menuName = "Syntax Realm/Effects/Interface Wand")]
public class InterfaceWandEffect : ItemEffect
{
    [SerializeField] private float lowHealthThreshold = 0.35f;
    [SerializeField] private float bonusMultiplier = 1.35f;

    public override float ModifyDamage(PlayerInventory inventory, float damage)
    {
        Health health = inventory.GetComponent<Health>();
        if (health != null && health.HealthPercent <= lowHealthThreshold)
            return damage * bonusMultiplier;
        return damage;
    }
}
