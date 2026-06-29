
// Shared helpers for finding enemy colliders during attacks.
using System.Collections.Generic;
using UnityEngine;

public static class CombatHitUtility
{
    private static int EnemyLayer => LayerMask.NameToLayer("Enemy");

    public static Collider[] OverlapEnemies(Vector3 center, float radius, LayerMask configuredMask)
    {
        int mask = configuredMask.value != 0 ? configuredMask.value : LayerMask.GetMask("Enemy");
        Collider[] hits = Physics.OverlapSphere(center, radius, mask, QueryTriggerInteraction.Collide);
        if (hits.Length > 0)
            return hits;

        hits = Physics.OverlapSphere(center, radius, Physics.AllLayers, QueryTriggerInteraction.Collide);
        List<Collider> filtered = new List<Collider>(hits.Length);
        foreach (Collider hit in hits)
        {
            if (IsEnemyCollider(hit))
                filtered.Add(hit);
        }

        return filtered.ToArray();
    }

    public static bool IsEnemyCollider(Collider hit)
    {
        if (hit == null)
            return false;

        if (hit.GetComponentInParent<PlayerMovement>() != null)
            return false;

        if (hit.CompareTag("Player"))
            return false;

        if (hit.isTrigger)
            return hit.GetComponentInParent<IDamageable>() != null;

        if (hit.CompareTag("Enemy"))
            return true;

        if (EnemyLayer >= 0 && hit.gameObject.layer == EnemyLayer)
            return true;

        return hit.GetComponentInParent<IDamageable>() != null;
    }

    public static IDamageable ResolveDamageTarget(Collider hit)
    {
        if (hit == null)
            return null;

        CMClone clone = hit.GetComponentInParent<CMClone>();
        if (clone != null)
            return clone;

        IDamageable damageable = hit.GetComponentInParent<IDamageable>();
        if (damageable == null)
            return null;

        if (damageable is Health health && hit.GetComponentInParent<EnemyAI>() != null)
            return hit.GetComponentInParent<EnemyAI>();

        return damageable;
    }
}
