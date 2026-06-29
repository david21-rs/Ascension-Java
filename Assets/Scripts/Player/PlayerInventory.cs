// Holds acquired items and routes effect callbacks each frame.
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private readonly List<ItemData> acquiredItems = new List<ItemData>();
    private Health playerHealth;
    private float lastCombatTime;

    void Awake()
    {
        playerHealth = GetComponent<Health>();
    }

    void Update()
    {
        foreach (ItemData item in acquiredItems)
            item.effect?.OnTick(this, Time.deltaTime);
    }

    public void AcquireItem(ItemData item)
    {
        if (item == null) return;
        acquiredItems.Add(item);
        item.effect?.OnAcquire(this);
        CombatTextManager.Show(transform.position + Vector3.up * 2f, item.itemName, GetRarityColor(item.rarity), CombatTextType.Heal);
        if (!string.IsNullOrEmpty(item.flavorDescription))
            CombatTextManager.Show(transform.position + Vector3.up * 2.8f, item.flavorDescription, Color.white, CombatTextType.Heal);
    }

    private static Color GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Uncommon: return new Color(0.4f, 0.9f, 0.5f);
            case ItemRarity.Rare: return new Color(0.45f, 0.65f, 1f);
            case ItemRarity.Legendary: return new Color(1f, 0.75f, 0.25f);
            default: return Color.white;
        }
    }

    public void OnHit(IDamageable target, Vector3 hitPosition)
    {
        lastCombatTime = Time.time;
        foreach (ItemData item in acquiredItems)
            item.effect?.OnHit(this, target, hitPosition);
    }

    public bool OnWouldDie()
    {
        foreach (ItemData item in acquiredItems)
        {
            if (item.effect != null && item.effect.OnWouldDie(this))
                return true;
        }
        return false;
    }

    public void OnRoomEnter()
    {
        foreach (ItemData item in acquiredItems)
            item.effect?.OnRoomEnter(this);
    }

    public float ModifyOutgoingDamage(float damage)
    {
        float result = damage;
        foreach (ItemData item in acquiredItems)
            result = item.effect != null ? item.effect.ModifyDamage(this, result) : result;
        return result;
    }

    public float ModifyIncomingDamage(float damage)
    {
        float result = damage;
        foreach (ItemData item in acquiredItems)
            result = item.effect != null ? item.effect.ModifyIncomingDamage(this, result) : result;
        return result;
    }

    public bool HasExtendedReach()
    {
        foreach (ItemData item in acquiredItems)
        {
            if (item.effect != null && item.effect.GrantsExtendedReach(this))
                return true;
        }
        return false;
    }

    public bool IsOutOfCombat(float requiredSeconds)
    {
        return Time.time - lastCombatTime >= requiredSeconds;
    }

    public void HealPlayer(float amount)
    {
        if (playerHealth != null)
            playerHealth.Heal(amount);
    }

    public void ForceSurvive()
    {
        if (playerHealth != null)
            playerHealth.SetHealth(1f);
    }

    public void ClearForNewRun()
    {
        acquiredItems.Clear();
    }

    public IReadOnlyList<ItemData> Items => acquiredItems;
}
