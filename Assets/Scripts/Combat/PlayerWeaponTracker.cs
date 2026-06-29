
// Tracks the player's most recently used weapon for ClassCast and JVM mimicry.
using UnityEngine;

public static class PlayerWeaponTracker
{
    public static string LastUsedWeaponId { get; private set; } = "scythe";

    public static void RecordWeaponUse(WeaponData weapon)
    {
        if (weapon == null || string.IsNullOrEmpty(weapon.weaponId)) return;
        LastUsedWeaponId = weapon.weaponId;
    }

    public static WeaponAttackStyle GetLastAttackStyle()
    {
        return LastUsedWeaponId switch
        {
            "sword" or "hammer" => WeaponAttackStyle.Thrust,
            "bow" => WeaponAttackStyle.Ranged,
            _ => WeaponAttackStyle.Sweep
        };
    }
}
