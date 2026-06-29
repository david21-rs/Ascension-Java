// Moving hitbox for player and enemy ranged attacks, with optional piercing.
using UnityEngine;
using System.Collections.Generic;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private bool isPlayerProjectile = true;

    private Vector3 direction;
    private Rigidbody rb;
    private bool piercing;
    private int maxPierceCount = 1;
    private int pierceCount;
    private readonly HashSet<IDamageable> piercedTargets = new HashSet<IDamageable>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector3 direction, float customDamage = -1)
    {
        this.direction = direction.normalized;
        if (customDamage > 0)
            this.damage = customDamage;

        rb.linearVelocity = this.direction * speed;

        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    public void ConfigurePiercing(int maxHits)
    {
        piercing = maxHits > 1;
        maxPierceCount = Mathf.Max(1, maxHits);
    }

    public void SetSpeed(float projectileSpeed) => speed = projectileSpeed;

    public void SetAsEnemyProjectile() => isPlayerProjectile = false;

    void OnTriggerEnter(Collider other)
    {
        if (isPlayerProjectile && other.CompareTag("Player"))
            return;
        if (!isPlayerProjectile && other.CompareTag("Enemy"))
            return;

        IDamageable damageableTarget = CombatHitUtility.ResolveDamageTarget(other);
        if (damageableTarget != null)
        {
            if (piercedTargets.Contains(damageableTarget))
                return;

            damageableTarget.TakeDamage(damage);
            piercedTargets.Add(damageableTarget);
            pierceCount++;

            if (!piercing || pierceCount >= maxPierceCount)
                Destroy(gameObject);
            return;
        }

        Health health = other.GetComponentInParent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
            if (!piercing || pierceCount >= maxPierceCount)
                Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}
