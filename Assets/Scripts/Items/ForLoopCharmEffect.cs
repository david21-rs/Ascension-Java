// On hit, bounces damage to nearby enemies with decay.
using UnityEngine;

[CreateAssetMenu(fileName = "ForLoopCharmEffect", menuName = "Syntax Realm/Effects/For Loop Charm")]
public class ForLoopCharmEffect : ItemEffect
{
    [SerializeField] private int maxBounces = 3;
    [SerializeField] private float bounceRadius = 4f;
    [SerializeField] private float damageDecay = 0.6f;
    [SerializeField] private LayerMask enemyLayer;

    public override void OnHit(PlayerInventory inventory, IDamageable primaryTarget, Vector3 hitPosition)
    {
        if (primaryTarget == null) return;

        float bounceDamage = inventory.ModifyOutgoingDamage(10f);
        Collider[] nearby = CombatHitUtility.OverlapEnemies(hitPosition, bounceRadius, enemyLayer);

        int bounces = 0;
        for (int i = 0; i < nearby.Length && bounces < maxBounces; i++)
        {
            IDamageable candidate = CombatHitUtility.ResolveDamageTarget(nearby[i]);
            if (candidate == null || candidate == primaryTarget) continue;

            candidate.TakeDamage(bounceDamage);
            CombatTextManager.ShowDamage(nearby[i].transform.position, bounceDamage);
            bounceDamage *= damageDecay;
            bounces++;
        }
    }
}
