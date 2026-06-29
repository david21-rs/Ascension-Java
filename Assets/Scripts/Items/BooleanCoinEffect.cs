// Item that alternates between bonus damage and extended reach.
using UnityEngine;

[CreateAssetMenu(fileName = "BooleanCoinEffect", menuName = "Syntax Realm/Effects/Boolean Coin")]
public class BooleanCoinEffect : ItemEffect
{
    [SerializeField] private float toggleInterval = 6f;
    [SerializeField] private float bonusDamageMultiplier = 1.5f;

    private float timer;
    private bool damageMode = true;
    private int stackCount;

    public override void OnAcquire(PlayerInventory inventory)
    {
        stackCount++;
        timer = 0f;
    }

    public override void OnTick(PlayerInventory inventory, float deltaTime)
    {
        timer += deltaTime;
        if (timer >= toggleInterval)
        {
            timer = 0f;
            damageMode = !damageMode;
        }
    }

    public override float ModifyDamage(PlayerInventory inventory, float damage)
    {
        return damageMode ? damage * bonusDamageMultiplier : damage;
    }

    public override bool GrantsExtendedReach(PlayerInventory inventory)
    {
        return !damageMode;
    }

    public bool IsDamageMode => damageMode;
}
