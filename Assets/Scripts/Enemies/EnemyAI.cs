using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour, IDamageable, IHealthReadable
{
    [Header("Health & Visuals")]
    [SerializeField] private float maxHealth = 100f; 
    [SerializeField] private Renderer enemyRenderer;
    [SerializeField] private Color damageFlashColor = Color.yellow;
    [SerializeField] private float flashDuration = 0.1f;
    
    private float currentHealth;
    private Color originalColor;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float chaseRange = 12f;
    [SerializeField] private float rotationSpeed = 360f;

    [Header("Attack Settings")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackRange = 2f;      
    [SerializeField] private float attackRadius = 1.5f;   
    [SerializeField] private float attackCooldown = 2.0f; 

    [Header("Animation Settings")]
    [SerializeField] private float windUpTime = 0.5f;     
    [SerializeField] private float lungeTime = 0.1f;      
    [SerializeField] private float lungeDistance = 2.5f;  
    [SerializeField] private float recoverTime = 1.0f;    
    
    // Internal Variables
    private Transform player;
    private Rigidbody rb;
    private CapsuleCollider bodyCollider;
    private float attackCooldownRemaining;
    private bool isAnimatingAttack = false;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    
    private enum State { Idle, Chasing, Attacking }
    private State currentState = State.Idle;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<CapsuleCollider>();

        Health legacyHealth = GetComponent<Health>();
        if (legacyHealth != null)
            Destroy(legacyHealth);
    }
    
    void Start()
    {
        currentHealth = maxHealth;

        // Save the original material color for the flash effect
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        EnemyHealthBar.Attach(transform, this);
    }
    
    void Update()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (player == null) return;
        
        if (attackCooldownRemaining > 0)
            attackCooldownRemaining -= Time.deltaTime;
        
        if (!isAnimatingAttack) 
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            switch (currentState)
            {
                case State.Idle:
                    if (distanceToPlayer <= chaseRange)
                        currentState = State.Chasing;
                    break;
                    
                case State.Chasing:
                    if (distanceToPlayer > chaseRange)
                        currentState = State.Idle;
                    else if (distanceToPlayer <= attackRange)
                        currentState = State.Attacking;
                    break;
                    
                case State.Attacking:
                    if (distanceToPlayer > attackRange)
                        currentState = State.Chasing;
                    break;
            }

            if (currentState != State.Idle)
            {
                Vector3 directionToPlayer = (player.position - transform.position).normalized;
                directionToPlayer.y = 0; 
                
                if (directionToPlayer.magnitude > 0.1f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed * Time.deltaTime
                    );
                }
            }
        }
    }
    
    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (player == null) return;

        if (isAnimatingAttack) 
        {
            rb.linearVelocity = Vector3.zero; 
            return;
        }

        switch (currentState)
        {
            case State.Idle:
                rb.linearVelocity = Vector3.zero;
                break;
                
            case State.Chasing:
                Vector3 direction = (player.position - transform.position).normalized;
                direction.y = 0;
                Vector3 moveVelocity = direction * moveSpeed;
                if (bodyCollider != null)
                    moveVelocity = CharacterMovementHelper.SlideAlongWalls(rb, bodyCollider, moveVelocity, Time.fixedDeltaTime);
                rb.linearVelocity = CharacterMovementHelper.FlatVelocity(moveVelocity);
                break;
                
            case State.Attacking:
                rb.linearVelocity = Vector3.zero;
                
                if (attackCooldownRemaining <= 0)
                {
                    StartCoroutine(PerformAttackLunge());
                }
                break;
        }
    }

    IEnumerator PerformAttackLunge()
    {
        isAnimatingAttack = true;
        attackCooldownRemaining = attackCooldown;

        AttackTelegraph.Show(transform.position, attackRadius, windUpTime);

        Vector3 targetDirection = (player.position - transform.position).normalized;
        targetDirection.y = 0; 

        float lockedY = rb.position.y;
        float timer = 0;
        while (timer < windUpTime)
        {
            timer += Time.deltaTime;
            Vector3 pos = rb.position - targetDirection * (Time.deltaTime * 1.5f);
            pos.y = lockedY;
            CharacterMovementHelper.MoveRigidbodyFlat(rb, pos);
            transform.Rotate(-50f * Time.deltaTime, 0, 0); 
            yield return null;
        }

        timer = 0;
        transform.rotation = Quaternion.LookRotation(targetDirection); 
        
        while (timer < lungeTime)
        {
            timer += Time.deltaTime;
            float speed = lungeDistance / lungeTime;
            Vector3 pos = rb.position + targetDirection * (speed * Time.deltaTime);
            pos.y = lockedY;
            CharacterMovementHelper.MoveRigidbodyFlat(rb, pos);
            yield return null;
        }

        DealDamage();

        Vector3 flatForward = transform.forward;
        flatForward.y = 0;
        transform.rotation = Quaternion.LookRotation(flatForward);

        yield return new WaitForSeconds(recoverTime);

        isAnimatingAttack = false;
    }
    
    private void DealDamage()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                IDamageable playerDamageable = hit.GetComponent<IDamageable>();
                if (playerDamageable != null)
                {
                    playerDamageable.TakeDamage(attackDamage);
                    CombatTextManager.ShowAttackName(transform.position, "STRIKE");
                }
                else 
                {
                    Health playerHealth = hit.GetComponent<Health>(); 
                    if (playerHealth != null)
                    {
                        playerHealth.TakeDamage(attackDamage);
                    }
                }
            }
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        CombatAudio.PlayEnemyDamaged();

        if (enemyRenderer != null && gameObject.activeInHierarchy)
        {
            StartCoroutine(FlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRoutine()
    {
        enemyRenderer.material.color = damageFlashColor;
        yield return new WaitForSeconds(flashDuration);
        enemyRenderer.material.color = originalColor;
    }

    private void Die()
    {
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}