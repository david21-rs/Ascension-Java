using UnityEngine;
using System.Collections;

// Memory leak enemy. Grows over time until it overflows.
// Weakness: Kill it fast. The longer it lives, the worse it gets.
public class OutOfMemoryEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    private float baseMaxHealth = 100f;

    [Header("Growth")]
    [SerializeField] private float growthInterval = 2f;   // Seconds between each growth tick
    [SerializeField] private float growthAmount = 0.1f;   // +10% scale per tick
    [SerializeField] private float maxScale = 3f;         // At 300% it explodes

    [Header("Movement")]
    [SerializeField] private float baseMoveSpeed = 4f;    // Gets slower as it grows
    [SerializeField] private float chaseRange = 12f;

    [Header("Slam Attack")]
    [SerializeField] private float baseSlamDamage = 25f;  // Scales up with size
    [SerializeField] private float baseSlamRadius = 2f;   // Scales up with size
    [SerializeField] private float slamCooldown = 4f;
    [SerializeField] private float attackRange = 4f;
    [SerializeField] private float riseHeight = 1.5f;
    [SerializeField] private float baseRiseTime = 1f;     // Gets longer as it grows (scarier tell)
    [SerializeField] private float slamDownTime = 0.15f;  // Always fast

    [Header("Heap Overflow (Max Size Explosion)")]
    [SerializeField] private float explosionDamage = 60f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float warningDuration = 3f;  // Flashes red for 3s before going off

    [Header("Visuals")]
    [SerializeField] private Renderer enemyRenderer;
    [SerializeField] private Color bodyColor = new Color(0.7f, 0.2f, 0.8f); // Purple blob
    [SerializeField] private Color damageFlashColor = Color.yellow;

    private float currentHealth;
    private float currentScale = 1f;
    private float growthTimer;
    private float slamCooldownRemaining;
    private bool isAttacking = false;
    private bool isExploding = false;
    private Rigidbody rb;
    private Transform player;

    private enum State { Idle, Chasing, Attacking }
    private State currentState = State.Idle;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
        baseMaxHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        if (enemyRenderer == null)
            enemyRenderer = GetComponentInChildren<Renderer>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        baseMaxHealth = maxHealth;
        SetColor(bodyColor);

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        EnemyHealthBar.Attach(transform, this);
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (player == null || isExploding) return;

        if (slamCooldownRemaining > 0) slamCooldownRemaining -= Time.deltaTime;

        // Passive growth tick
        growthTimer += Time.deltaTime;
        if (growthTimer >= growthInterval)
        {
            growthTimer = 0f;
            Grow();
        }

        if (isAttacking) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > chaseRange)
            currentState = State.Idle;
        else if (dist <= attackRange && slamCooldownRemaining <= 0)
        {
            currentState = State.Attacking;
            StartCoroutine(PerformSlam());
        }
        else
            currentState = State.Chasing;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate()) return;
        if (player == null || isAttacking || isExploding) return;

        switch (currentState)
        {
            case State.Idle:
                rb.linearVelocity = Vector3.zero;
                break;

            case State.Chasing:
                Vector3 dir = (player.position - transform.position).normalized;
                dir.y = 0;
                float speed = baseMoveSpeed / currentScale;
                rb.linearVelocity = CharacterMovementHelper.FlatVelocity(dir * speed);

                if (dir.magnitude > 0.1f)
                {
                    Quaternion target = Quaternion.LookRotation(dir);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, target, 360f * Time.fixedDeltaTime);
                }
                break;

            case State.Attacking:
                rb.linearVelocity = Vector3.zero;
                break;
        }
    }

    // Growth phase
    private void Grow()
    {
        if (isExploding) return;

        currentScale += growthAmount;

        if (currentScale >= maxScale)
        {
            currentScale = maxScale;
            StartCoroutine(HeapOverflow());
            return;
        }

        transform.localScale = Vector3.one * currentScale;
        float hpPct = HealthPercent;
        maxHealth = baseMaxHealth * currentScale;
        currentHealth = maxHealth * hpPct;
    }

    // Slam attack
    // The tell gets longer the bigger it is, giving more warning for a more dangerous hit
    private IEnumerator PerformSlam()
    {
        isAttacking = true;
        slamCooldownRemaining = slamCooldown;

        float scaledRiseTime = baseRiseTime * (0.5f + currentScale * 0.5f);
        float radius = baseSlamRadius * currentScale;
        AttackTelegraph.Show(transform.position, radius, scaledRiseTime);

        rb.isKinematic = true;
        Vector3 groundPos = transform.position;
        Vector3 risePos = groundPos + Vector3.up * riseHeight;

        float elapsed = 0f;
        while (elapsed < scaledRiseTime)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(groundPos, risePos, elapsed / scaledRiseTime);
            yield return null;
        }

        // Slam down fast
        elapsed = 0f;
        while (elapsed < slamDownTime)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(risePos, groundPos, elapsed / slamDownTime);
            yield return null;
        }
        transform.position = groundPos;

        // Damage scales with current size (radius already computed for telegraph)
        float damage = baseSlamDamage * currentScale;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target != null)
                {
                    target.TakeDamage(damage);
                    CombatTextManager.ShowAttackName(transform.position, "SLAM");
                }
            }
        }

        rb.isKinematic = false;
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
    }

    // Heap overflow death at max size
    // Flashes red for 3 seconds as a warning, then explodes and dies
    private IEnumerator HeapOverflow()
    {
        isExploding = true;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        // Flash red briefly so the player can run.
        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            // Toggle flash state every 0.3s
            bool flashOn = (int)(elapsed / 0.3f) % 2 == 0;
            SetColor(flashOn ? Color.red : bodyColor);
            yield return null;
        }

        // Explosion
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target != null)
                {
                    target.TakeDamage(explosionDamage);
                    CombatTextManager.ShowAttackName(transform.position, "HEAP OVERFLOW");
                }
            }
        }

        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }

    // IDamageable
    public void TakeDamage(float damageAmount)
    {
        if (isExploding) return;

        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);

        if (gameObject.activeInHierarchy)
            StartCoroutine(FlashRoutine());

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }

    private IEnumerator FlashRoutine()
    {
        SetColor(damageFlashColor);
        yield return new WaitForSeconds(0.1f);
        SetColor(bodyColor);
    }

    private void SetColor(Color color)
    {
        if (enemyRenderer != null)
            enemyRenderer.material.color = color;
    }

    void OnDrawGizmosSelected()
    {
        float scale = Application.isPlaying ? currentScale : 1f;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // These scale in the editor so you can see how big they get
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, baseSlamRadius * scale);

        Gizmos.color = new Color(1f, 0.4f, 0f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}