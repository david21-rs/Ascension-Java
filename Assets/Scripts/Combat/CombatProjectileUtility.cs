// Spawns and configures enemy projectile prefabs.
using UnityEngine;

public static class CombatProjectileUtility
{
    public static GameObject SpawnEnemyProjectile(Vector3 position, Vector3 direction, float damage, Color color, float scale = 0.35f)
    {
        GameObject proj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        proj.name = "EnemyProjectile";
        proj.transform.position = position;
        proj.transform.localScale = Vector3.one * scale;
        proj.GetComponent<Renderer>().material.color = color;
        Object.Destroy(proj.GetComponent<Collider>());

        SphereCollider trigger = proj.AddComponent<SphereCollider>();
        trigger.isTrigger = true;

        Rigidbody rb = proj.GetComponent<Rigidbody>();
        if (rb == null) rb = proj.AddComponent<Rigidbody>();
        rb.useGravity = false;

        Projectile projectile = proj.AddComponent<Projectile>();
        projectile.SetAsEnemyProjectile();
        projectile.Initialize(direction.normalized, damage);
        return proj;
    }

    public static void StripBlockingCollider(GameObject obj)
    {
        if (obj == null) return;
        Collider col = obj.GetComponent<Collider>();
        if (col != null)
            Object.Destroy(col);
    }
}
