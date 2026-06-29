// Cycles through valid, transition, and invalid states with different behavior.
using UnityEngine;
using System.Collections;

public enum IllegalStateMode { Valid, Transition, Invalid }

[RequireComponent(typeof(Rigidbody))]
public class IllegalStateEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackDamage = 12f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1.2f;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private float attackTimer;
    private IllegalStateMode mode = IllegalStateMode.Valid;
    private float modeTimer;
    private bool healing;
    private Renderer statusLight;
    private bool isDead;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {
        currentHealth = maxHealth;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        GameObject light = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        light.transform.SetParent(transform, false);
        light.transform.localPosition = new Vector3(0f, 1.2f, 0.3f);
        light.transform.localScale = Vector3.one * 0.25f;
        Object.Destroy(light.GetComponent<Collider>());
        statusLight = light.GetComponent<Renderer>();
        SetLightColor(Color.green);
        EnemyHealthBar.Attach(transform, this);
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null) return;

        if (mode == IllegalStateMode.Transition)
        {
            modeTimer -= Time.deltaTime;
            SetLightColor(Color.yellow);
            rb.linearVelocity = Vector3.zero;
            attackTimer -= Time.deltaTime;
            if (modeTimer <= 0f && healing)
            {
                float heal = maxHealth * EnemyConfig.IllegalStateHealPercent;
                currentHealth = Mathf.Min(maxHealth, currentHealth + heal);
                mode = IllegalStateMode.Valid;
                healing = false;
                SetLightColor(Color.green);
            }
            else if (modeTimer <= 0f)
            {
                mode = IllegalStateMode.Valid;
                SetLightColor(Color.green);
            }
        }
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null || mode == IllegalStateMode.Transition) return;

        attackTimer -= Time.fixedDeltaTime;

        float speed = mode == IllegalStateMode.Invalid ? moveSpeed * 2f : moveSpeed;
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;

        if (mode == IllegalStateMode.Invalid)
        {
            Vector2 jitter = Random.insideUnitCircle * 0.5f;
            dir += new Vector3(jitter.x, 0f, jitter.y);
        }

        if (dir.magnitude > attackRange)
        {
            rb.linearVelocity = dir.normalized * speed;
            transform.rotation = Quaternion.LookRotation(dir.normalized);
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            TryMelee();
        }
    }

    private void TryMelee()
    {
        if (player == null || attackTimer > 0f) return;
        attackTimer = attackCooldown;

        IDamageable d = player.GetComponent<IDamageable>();
        d?.TakeDamage(attackDamage * (mode == IllegalStateMode.Invalid ? 0.6f : 1f));
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        if (mode == IllegalStateMode.Transition)
        {
            healing = false;
            mode = IllegalStateMode.Valid;
            SetLightColor(Color.green);
        }

        float mult = mode == IllegalStateMode.Invalid ? 2f : 1f;
        currentHealth -= damageAmount * mult;
        CombatTextManager.ShowDamage(transform.position, damageAmount * mult);

        if (mode == IllegalStateMode.Valid && Random.value < EnemyConfig.IllegalStateCorruptionChance)
            EnterInvalid();

        if (currentHealth <= 0f) Die();
        else if (mode == IllegalStateMode.Invalid && Random.value < 0.15f)
            BeginValidation();
    }

    private void EnterInvalid()
    {
        mode = IllegalStateMode.Invalid;
        SetLightColor(Color.red);
        CombatTextManager.ShowAttackName(transform.position, "INVALID STATE");
    }

    private void BeginValidation()
    {
        mode = IllegalStateMode.Transition;
        modeTimer = EnemyConfig.IllegalStateTransitionDuration;
        healing = true;
    }

    private void SetLightColor(Color c)
    {
        if (statusLight != null) statusLight.material.color = c;
    }

    private void Die()
    {
        isDead = true;
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
}
