using UnityEngine;
using UnityEngine.InputSystem;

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
    // CHANGE 1: Swapped Animator for our new script
    [SerializeField] private PlayerProceduralAnim animScript; 

    private PlayerMovement movement;
    private PlayerInputActions inputActions;
    private float attackCooldownRemaining;
    private float specialCooldownRemaining;
    private float castCooldownRemaining;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        inputActions = new PlayerInputActions();
        
        if (animScript == null) animScript = GetComponent<PlayerProceduralAnim>();
    }

    private void OnEnable()
    {
        inputActions.Player.Attack.performed += OnAttackPerformed;
        inputActions.Player.Special.performed += OnSpecialPerformed;
        inputActions.Player.Cast.performed += OnCastPerformed; 
        inputActions.Player.Attack.Enable();
        inputActions.Player.Special.Enable();
        inputActions.Player.Cast.Enable(); 
    }

    private void OnDisable()
    {
        inputActions.Player.Attack.performed -= OnAttackPerformed;
        inputActions.Player.Special.performed -= OnSpecialPerformed;
        inputActions.Player.Cast.performed -= OnCastPerformed; 
        inputActions.Player.Attack.Disable();
        inputActions.Player.Special.Disable();
        inputActions.Player.Cast.Disable(); 
    }

    void Update()
    {
        if (attackCooldownRemaining > 0) attackCooldownRemaining -= Time.deltaTime;
        if (specialCooldownRemaining > 0) specialCooldownRemaining -= Time.deltaTime;
        if (castCooldownRemaining > 0) castCooldownRemaining -= Time.deltaTime;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (attackCooldownRemaining <= 0) PerformAttack();
    }

    private void OnSpecialPerformed(InputAction.CallbackContext context)
    {
        if (specialCooldownRemaining <= 0) PerformSpecialAttack();
    }
    
    private void OnCastPerformed(InputAction.CallbackContext context)
    {
        if (castCooldownRemaining <= 0) PerformCast();
    }

    private void PerformCast()
    {
        castCooldownRemaining = castCooldown;

        // CHANGE 2: Trigger Cast Animation
        if (animScript != null) animScript.TriggerCast();

        Vector3 direction = movement.GetFacingDirection();
        Vector3 spawnPos = transform.position + direction * projectileSpawnOffset;
        spawnPos.y = transform.position.y; 

        if (projectilePrefab != null)
        {
            GameObject projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            Projectile proj = projectile.GetComponent<Projectile>();
            if (proj != null) proj.Initialize(direction);
        }
        Debug.Log("Cast Projectile!");
    }
    
    private void PerformAttack()
    {
        attackCooldownRemaining = attackCooldown;
        
        // CHANGE 3: Trigger Attack Animation
        if (animScript != null) animScript.TriggerAttack();

        Vector3 attackDirection = movement.GetFacingDirection();
        Vector3 attackPosition = transform.position + attackDirection * attackRange;
        Collider[] hits = Physics.OverlapSphere(attackPosition, attackRadius, enemyLayer);

        foreach (Collider hit in hits)
        {
            Health enemyHealth = hit.GetComponent<Health>();
            if (enemyHealth != null) enemyHealth.TakeDamage(attackDamage);
        }

        if (attackEffectPrefab != null)
            Instantiate(attackEffectPrefab, attackPosition, Quaternion.identity);
        Debug.Log("Attack!");
    }

    private void PerformSpecialAttack()
    {
        specialCooldownRemaining = specialCooldown;

        // CHANGE 4: Use Cast animation for special too, or make a new one
        if (animScript != null) animScript.TriggerCast(); 

        Vector3 attackDirection = movement.GetFacingDirection();
        Vector3 attackPosition = transform.position + attackDirection * specialRange;
        Collider[] hits = Physics.OverlapSphere(attackPosition, specialRadius, enemyLayer);

        foreach (Collider hit in hits)
        {
            Health enemyHealth = hit.GetComponent<Health>();
            if (enemyHealth != null) enemyHealth.TakeDamage(specialDamage);
        }

        if (attackEffectPrefab != null)
        {
            GameObject effect = Instantiate(attackEffectPrefab, attackPosition, Quaternion.identity);
            effect.transform.localScale = Vector3.one * 2;
        }
        Debug.Log("Special Attack!");
    }

    void OnDrawGizmosSelected()
    {
        if (movement == null) movement = GetComponent<PlayerMovement>();
        if (movement == null) return;
        Vector3 direction = movement.GetFacingDirection();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + direction * attackRange, attackRadius);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position + direction * specialRange, specialRadius);
    }
}