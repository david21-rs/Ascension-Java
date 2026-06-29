// Enemy that grows over time until it overflows and explodes.
using UnityEngine;
using System.Collections;

public class OutOfMemoryEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    private float baseMaxHealth = 100f;

    [Header("Growth")]
    [SerializeField] private float growthInterval = 2f;
    [SerializeField] private float growthAmount = 0.1f;
    [SerializeField] private float maxScale = 3f;

    [Header("Movement")]
    [SerializeField] private float baseMoveSpeed = 4f;
    [SerializeField] private float chaseRange = 12f;

    [Header("Slam Attack")]
    [SerializeField] private float baseSlamDamage = 25f;
    [SerializeField] private float baseSlamRadius = 2f;
    [SerializeField] private float slamCooldown = 4f;
    [SerializeField] private float attackRange = 4f;
    [SerializeField] private float riseHeight = 1.5f;
    [SerializeField] private float baseRiseTime = 1f;
    [SerializeField] private float slamDownTime = 0.15f;

    [Header("Heap Overflow (Max Size Explosion)")]
    [SerializeField] private float explosionDamage = 60f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float warningDuration = 3f;

    [Header("Visuals")]
    [SerializeField] private Renderer enemyRenderer;
    [SerializeField] private Color bodyColor = new Color(0.7f, 0.2f, 0.8f);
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

        elapsed = 0f;
        while (elapsed < slamDownTime)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(risePos, groundPos, elapsed / slamDownTime);
            yield return null;
        }
        transform.position = groundPos;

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

    private IEnumerator HeapOverflow()
    {
        isExploding = true;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;
            bool flashOn = (int)(elapsed / 0.3f) % 2 == 0;
            SetColor(flashOn ? Color.red : bodyColor);
            yield return null;
        }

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

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, baseSlamRadius * scale);

        Gizmos.color = new Color(1f, 0.4f, 0f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
