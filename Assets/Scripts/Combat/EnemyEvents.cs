// Static event raised when any enemy dies.
using System;
using UnityEngine;

public static class EnemyEvents
{
    public static event Action<GameObject> OnEnemyKilled;

    public static void RaiseEnemyKilled(GameObject enemy)
    {
        if (enemy == null) return;
        OnEnemyKilled?.Invoke(enemy);
    }
}
