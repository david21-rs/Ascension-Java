using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private bool isPlayerProjectile = true;

    private Vector3 direction;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // Projectiles don't fall
        Destroy(gameObject, lifetime);
    }

    public void Initialize(Vector3 direction, float customDamage = -1)
    {
        this.direction = direction.normalized;
        if (customDamage > 0)
            this.damage = customDamage;

        rb.linearVelocity = this.direction * speed;

        // Rotate to face direction
        if (direction.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Don't hit shooter
        if (isPlayerProjectile && other.CompareTag("Player"))
            return;
        if (!isPlayerProjectile && other.CompareTag("Enemy"))
            return; // This needs an "Enemy" tag on enemies to work

        // Damage targets
        Health health = other.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Hit wall - This needs a "Wall" tag on walls to work
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}