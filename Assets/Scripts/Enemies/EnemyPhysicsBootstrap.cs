
// Ensures every spawned enemy has ground snap and unstuck helpers attached.
using UnityEngine;

public static class EnemyPhysicsBootstrap
{
    public static void Ensure(GameObject enemy)
    {
        if (enemy == null) return;

        Rigidbody rb = enemy.GetComponent<Rigidbody>();
        if (rb == null) return;

        if (enemy.GetComponent<EnemyGroundSnap>() == null)
            enemy.AddComponent<EnemyGroundSnap>();

        if (enemy.GetComponent<EnemyUnstuckController>() == null)
            enemy.AddComponent<EnemyUnstuckController>();
    }
}
