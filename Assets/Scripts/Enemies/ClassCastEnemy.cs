// Mimics the player's last weapon style and punishes bad casts.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class ClassCastEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float attackDamage = 18f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 1.5f;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private float attackTimer;
    private bool isDead;
    private bool inFrenzy;
    private bool inCorruption;
    private float corruptionTimer;
    private float corruptionCooldown;
    private WeaponAttackStyle mimicStyle;
    private Renderer bodyRenderer;
    private Color baseColor = new Color(0.55f, 0.35f, 0.75f);

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        bodyRenderer = GetComponentInChildren<Renderer>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        RefreshMimicry();
        EnemyHealthBar.Attach(transform, this);
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null) return;

        mimicStyle = PlayerWeaponTracker.GetLastAttackStyle();
        attackTimer -= Time.deltaTime;
        corruptionCooldown -= Time.deltaTime;

        if (!inFrenzy && currentHealth / maxHealth < EnemyConfig.ClassCastFrenzyHpThreshold)
            EnterFrenzy();

        if (inCorruption)
        {
            corruptionTimer -= Time.deltaTime;
            if (corruptionTimer <= 0f) inCorruption = false;
        }
        else if (corruptionCooldown <= 0f)
            StartCoroutine(CastCorruption());
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null) return;

        float speed = moveSpeed * (inFrenzy ? 2f : 1f);
        Vector3 dir = (player.position - transform.position);
        dir.y = 0f;
        float dist = dir.magnitude;
        if (dist > attackRange)
        {
            Vector3 velocity = dir.normalized * speed;
            CapsuleCollider capsule = GetComponent<CapsuleCollider>();
            if (capsule != null)
                velocity = CharacterMovementHelper.SlideAlongWalls(rb, capsule, velocity, Time.fixedDeltaTime);
            rb.linearVelocity = velocity;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(dir.normalized);
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            if (attackTimer <= 0f)
                PerformMimicAttack();
        }
    }

    private void RefreshMimicry()
    {
        mimicStyle = PlayerWeaponTracker.GetLastAttackStyle();
        if (bodyRenderer != null)
        {
            Color c = mimicStyle switch
            {
                WeaponAttackStyle.Thrust => new Color(0.7f, 0.7f, 0.85f),
                WeaponAttackStyle.Ranged => new Color(0.45f, 0.75f, 0.95f),
                _ => new Color(0.95f, 0.55f, 0.2f)
            };
            bodyRenderer.material.color = Color.Lerp(baseColor, c, 0.6f);
        }
    }

    private IEnumerator CastCorruption()
    {
        corruptionCooldown = EnemyConfig.ClassCastCorruptionInterval;
        inCorruption = true;
        corruptionTimer = EnemyConfig.ClassCastCorruptionDuration;
        CombatTextManager.ShowAttackName(transform.position, "INVALID CAST");
        yield return new WaitForSeconds(0.5f);
        RefreshMimicry();
    }

    private void EnterFrenzy()
    {
        inFrenzy = true;
        CombatTextManager.ShowAttackName(transform.position, "FRENZY");
    }

    private void PerformMimicAttack()
    {
        attackTimer = attackCooldown * (inFrenzy ? 0.5f : 1f);
        float dmg = attackDamage * (inFrenzy ? 0.5f : 1f);
        RefreshMimicry();

        if (mimicStyle == WeaponAttackStyle.Ranged)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            CombatProjectileUtility.SpawnEnemyProjectile(
                transform.position + Vector3.up + dir, dir, dmg, Color.magenta);
        }
        else
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);
            foreach (Collider hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    IDamageable d = hit.GetComponent<IDamageable>();
                    d?.TakeDamage(dmg);
                }
            }
        }
        CombatTextManager.ShowAttackName(transform.position, "CAST");
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        if (inFrenzy) currentHealth -= damageAmount * 0.5f;
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        isDead = true;
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
}
