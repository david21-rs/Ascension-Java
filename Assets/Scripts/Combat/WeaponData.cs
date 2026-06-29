// ScriptableObject stats for a weapon's damage, combo, and cast.
using UnityEngine;

public class WeaponData : ScriptableObject
{
    [Header("Basic Info")]
    public string weaponName = "Weapon";
    [TextArea(2, 4)] public string description;
    public WeaponAttackStyle attackStyle = WeaponAttackStyle.Sweep;

    [Header("Combat Stats")]
    public float damage = 10f;
    [Range(0.5f, 5f)] public float attackSpeed = 1f;
    [Range(1f, 5f)] public float attackRange = 2f;
    [Range(30f, 360f)] public float attackAngle = 90f;
    public float knockbackForce = 5f;
    public int maxTargets = 99;

    [Header("Combo")]
    public bool canCombo;
    public float comboWindow = 0.5f;
    public int comboLength = 3;
    [Range(0.5f, 1.5f)] public float comboDamageMultiplier = 1f;

    [Header("Cast (Right Click)")]
    public string castName = "Cast";
    [TextArea(1, 3)] public string castDescription = "A powerful ability.";
    public WeaponCastType castType = WeaponCastType.SpinAOE;
    public float castDamage = 45f;
    public float castCooldown = 10f;
    public float castRange = 4f;
    public Color castColor = new Color(0.4f, 0.8f, 1f);

    [Header("Ranged")]
    public bool firesProjectiles;
    public float projectileSpeed = 18f;
    public string weaponId = "scythe";

    [Header("Visuals")]
    public GameObject weaponPrefab;
    public Color damageColor = Color.red;
    public GameObject hitEffectPrefab;

    public float GetAttackCooldown() => 1f / attackSpeed;
}
