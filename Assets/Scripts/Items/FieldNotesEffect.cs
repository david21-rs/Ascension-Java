// Slowly heals the player while out of combat.
using UnityEngine;

[CreateAssetMenu(fileName = "FieldNotesEffect", menuName = "Syntax Realm/Effects/Field Notes")]
public class FieldNotesEffect : ItemEffect
{
    [SerializeField] private float baseInterval = 5f;
    [SerializeField] private float healAmount = 1f;
    [SerializeField] private float outOfCombatTime = 2f;

    private float timer;
    private int stackCount;

    public override void OnAcquire(PlayerInventory inventory)
    {
        stackCount++;
    }

    public override void OnTick(PlayerInventory inventory, float deltaTime)
    {
        if (inventory == null || !inventory.IsOutOfCombat(outOfCombatTime))
            return;

        timer += deltaTime;
        float interval = baseInterval / (1f + (stackCount - 1) * 0.25f);

        if (timer >= interval)
        {
            timer = 0f;
            inventory.HealPlayer(healAmount);
        }
    }
}
