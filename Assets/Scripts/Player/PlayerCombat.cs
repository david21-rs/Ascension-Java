// Routes input to weapon attacks, sidearm pistol, and legacy melee fallbacks.
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Special Attack")]
    [SerializeField] private float specialDamage = 40f;
    [SerializeField] private float specialRange = 3f;
    [SerializeField] private float specialRadius = 2.5f;
    [SerializeField] private float specialCooldown = 2f;

    [Header("Cast Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float castCooldown = 1f;
    [SerializeField] private float projectileSpawnOffset = 1f;

    [Header("Visuals")]
    [SerializeField] private GameObject attackEffectPrefab;
    [SerializeField] private PlayerProceduralAnim animScript;

    private PlayerMovement movement;
    private PlayerInventory inventory;
    private WeaponController weaponController;
    private PlayerInputProvider inputProvider;
    private InputAction attackAction;
    private InputAction specialAction;
    private InputAction castAction;
    private bool combatHandlersRegistered;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        inventory = GetComponent<PlayerInventory>();
        weaponController = GetComponent<WeaponController>();
        inputProvider = GetComponent<PlayerInputProvider>();
        if (inputProvider == null)
            inputProvider = gameObject.AddComponent<PlayerInputProvider>();

        attackAction = inputProvider.AttackAction;
        specialAction = inputProvider.SpecialAction;
        castAction = inputProvider.CastAction;
        if (animScript == null) animScript = GetComponent<PlayerProceduralAnim>();

        if (enemyLayer.value == 0)
            enemyLayer = LayerMask.GetMask("Enemy");
    }

    private float attackCooldownRemaining;
    private float specialCooldownRemaining;
    private float castCooldownRemaining;
    private bool attackCommittedThisFrame;

    public bool WasAttackCommittedThisFrame => attackCommittedThisFrame;

    private void OnEnable()
    {
        CacheInputActions();
        RegisterCombatHandlers();
    }

    private void CacheInputActions()
    {
        if (inputProvider == null)
            inputProvider = GetComponent<PlayerInputProvider>();

        if (inputProvider == null) return;

        attackAction = inputProvider.AttackAction;
        specialAction = inputProvider.SpecialAction;
        castAction = inputProvider.CastAction;
    }

    private void OnDisable()
    {
        UnregisterCombatHandlers();
    }

    private void RegisterCombatHandlers()
    {
        if (combatHandlersRegistered) return;
        if (attackAction == null || specialAction == null || castAction == null) return;

        attackAction.performed += OnAttackPerformed;
        specialAction.performed += OnSpecialPerformed;
        castAction.performed += OnCastPerformed;
        combatHandlersRegistered = true;
    }

    private void UnregisterCombatHandlers()
    {
        if (!combatHandlersRegistered) return;

        if (attackAction != null)
            attackAction.performed -= OnAttackPerformed;
        if (specialAction != null)
            specialAction.performed -= OnSpecialPerformed;
        if (castAction != null)
            castAction.performed -= OnCastPerformed;

        combatHandlersRegistered = false;
    }

    void Update()
    {
        attackCommittedThisFrame = false;
        if (attackCooldownRemaining > 0) attackCooldownRemaining -= Time.deltaTime;
        if (specialCooldownRemaining > 0) specialCooldownRemaining -= Time.deltaTime;
        if (castCooldownRemaining > 0) castCooldownRemaining -= Time.deltaTime;
    }

    private bool IsBlocked()
    {
        if (!GameplayStateManager.CanControlPlayer()) return true;
        return movement != null && movement.IsStunned;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (IsBlocked()) return;
        attackCommittedThisFrame = true;

        if (weaponController != null)
        {
            weaponController.Attack();
            return;
        }

        if (attackCooldownRemaining <= 0) PerformAttack();
    }

    private void OnSpecialPerformed(InputAction.CallbackContext context)
    {
        if (IsBlocked()) return;

        if (weaponController != null)
        {
            weaponController.PerformHeavyAttack();
            return;
        }

        if (specialCooldownRemaining <= 0) PerformSpecialAttack();
    }

    private void OnCastPerformed(InputAction.CallbackContext context)
    {
        if (IsBlocked()) return;
        if (castCooldownRemaining <= 0) PerformCast();
    }

    private void PerformCast()
    {
        if (!GameplayStateManager.CanControlPlayer()) return;

        castCooldownRemaining = castCooldown;
        if (animScript == null)
            animScript = GetComponent<PlayerProceduralAnim>();
        animScript?.RefreshRig();
        animScript?.TriggerCast();

        if (movement == null)
            movement = GetComponent<PlayerMovement>();
        Vector3 direction = movement != null
            ? movement.GetAimDirection(includeVertical: true)
            : transform.forward;
        Vector3 spawnPos = transform.position + Vector3.up * 0.5f + direction * projectileSpawnOffset;

        if (projectilePrefab != null)
        {
            GameObject projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            Projectile proj = projectile.GetComponent<Projectile>();
            if (proj != null) proj.Initialize(direction);
        }
    }

    private void PerformAttack()
    {
        attackCooldownRemaining = attackCooldown;
        if (animScript != null) animScript.TriggerAttack(0);

        float damage = attackDamage;
        if (inventory != null)
            damage = inventory.ModifyOutgoingDamage(damage);

        Vector3 attackDirection = movement.GetAimDirection(includeVertical: true);
        Vector3 attackPosition = transform.position + Vector3.up * 0.5f + attackDirection * attackRange;

        ApplyDamageInRadius(attackPosition, attackRadius, damage, attackDirection);
    }

    private void PerformSpecialAttack()
    {
        specialCooldownRemaining = specialCooldown;
        if (animScript != null) animScript.TriggerAttack(2);

        float damage = specialDamage;
        if (inventory != null)
            damage = inventory.ModifyOutgoingDamage(damage);

        Vector3 attackDirection = movement.GetAimDirection(includeVertical: true);
        Vector3 attackPosition = transform.position + Vector3.up * 0.5f + attackDirection * specialRange;

        ApplyDamageInRadius(attackPosition, specialRadius, damage, attackDirection);

        if (attackEffectPrefab != null)
        {
            GameObject effect = Instantiate(attackEffectPrefab, attackPosition, Quaternion.identity);
            effect.transform.localScale = Vector3.one * 2;
        }
    }

    private void ApplyDamageInRadius(Vector3 center, float radius, float damage, Vector3 direction)
    {
        Collider[] hits = CombatHitUtility.OverlapEnemies(center, radius, enemyLayer);
        HashSet<IDamageable> enemiesHitThisSwing = new HashSet<IDamageable>();

        foreach (Collider hit in hits)
        {
            IDamageable damageableTarget = ResolveDamageTarget(hit);
            if (damageableTarget == null || enemiesHitThisSwing.Contains(damageableTarget))
                continue;

            damageableTarget.TakeDamage(damage);
            enemiesHitThisSwing.Add(damageableTarget);
            CombatTextManager.ShowDamage(hit.transform.position, damage);

            if (inventory != null)
                inventory.OnHit(damageableTarget, hit.transform.position);
        }

        if (attackEffectPrefab != null)
            Instantiate(attackEffectPrefab, center, Quaternion.identity);
    }

    private static IDamageable ResolveDamageTarget(Collider hit) => CombatHitUtility.ResolveDamageTarget(hit);

    void OnDrawGizmosSelected()
    {
        if (movement == null) movement = GetComponent<PlayerMovement>();
        if (movement == null) return;
        Vector3 direction = movement.GetAimDirection(includeVertical: true);
        Gizmos.color = Color.red;
        Vector3 attackPosition = transform.position + direction * attackRange;
        Gizmos.DrawWireSphere(attackPosition, attackRadius);
    }
}
