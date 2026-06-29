// Blocks one player action type and counters with heavy damage.
using UnityEngine;
using System.Collections;

public enum PlayerActionType { Melee, Projectile, Dash }

[RequireComponent(typeof(Rigidbody))]
public class UnsupportedOperationEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 120f;
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float counterDamage = 35f;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private PlayerActionType supported = PlayerActionType.Melee;
    private float rotateTimer;
    private bool totalRejection;
    private float shieldBreakTimer;
    private bool shieldBroken;
    private bool isDead;
    private GameObject shieldVisual;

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
        BuildShield();
        EnemyHealthBar.Attach(transform, this);
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead) return;

        if (currentHealth / maxHealth < EnemyConfig.UnsupportedOperationRejectionHpThreshold)
            totalRejection = true;

        rotateTimer -= Time.deltaTime;
        if (rotateTimer <= 0f)
        {
            rotateTimer = EnemyConfig.UnsupportedOperationRotateInterval;
            supported = (PlayerActionType)(((int)supported + 1) % 3);
            CombatTextManager.ShowAttackName(transform.position + Vector3.up * 2f, $"SUPPORTED: {supported}");
        }

        if (totalRejection)
        {
            shieldBreakTimer -= Time.deltaTime;
            if (shieldBreakTimer <= 0f)
            {
                shieldBroken = !shieldBroken;
                shieldBreakTimer = 5f;
                if (shieldVisual != null)
                    shieldVisual.GetComponent<Renderer>().material.color = shieldBroken ? Color.white : Color.red;
            }
        }

        CheckPlayerAction();
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null) return;
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        rb.linearVelocity = dir.normalized * moveSpeed * 0.5f;
    }

    private void BuildShield()
    {
        shieldVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shieldVisual.transform.SetParent(transform, false);
        shieldVisual.transform.localPosition = new Vector3(0f, 1f, 0.8f);
        shieldVisual.transform.localScale = new Vector3(1.5f, 1.8f, 0.15f);
        Object.Destroy(shieldVisual.GetComponent<Collider>());
        shieldVisual.GetComponent<Renderer>().material.color = Color.green;
    }

    private void CheckPlayerAction()
    {
        if (player == null) return;
        PlayerCombat combat = player.GetComponent<PlayerCombat>();
        PlayerMovement move = player.GetComponent<PlayerMovement>();
        WeaponController weapon = player.GetComponent<WeaponController>();
        if (combat == null) return;

        PlayerActionType committed = PlayerActionType.Melee;
        if (move != null && move.IsDashing()) committed = PlayerActionType.Dash;
        else if (weapon != null && weapon.IsAttacking && PlayerWeaponTracker.GetLastAttackStyle() == WeaponAttackStyle.Ranged)
            committed = PlayerActionType.Projectile;

        if (!combat.WasAttackCommittedThisFrame) return;

        if (committed == supported && (!totalRejection || shieldBroken))
            return;

        CounterAttack();
    }

    private void CounterAttack()
    {
        if (player == null) return;
        transform.position = Vector3.Lerp(transform.position, player.position, 0.85f);
        IDamageable d = player.GetComponent<IDamageable>();
        d?.TakeDamage(counterDamage);
        CombatTextManager.ShowAttackName(transform.position, "UNSUPPORTED!");
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;
        if (totalRejection && !shieldBroken) return;

        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        isDead = true;
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
}
