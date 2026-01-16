using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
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
    [SerializeField] private float windUpTime = 0.5f;     // How long it pulls back
    [SerializeField] private float lungeTime = 0.1f;      // How fast it hits
    [SerializeField] private float lungeDistance = 2.5f;  // How far it lunges
    [SerializeField] private float recoverTime = 1.0f;    // Pause after attacking
    
    // Internal Variables
    private Transform player;
    private Rigidbody rb;
    private float attackCooldownRemaining;
    private bool isAnimatingAttack = false; // Locks movement while attacking
    
    private enum State { Idle, Chasing, Attacking }
    private State currentState = State.Idle;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }
    
    void Update()
    {
        if (player == null) return;
        
        // 1. Cooldown Timer
        if (attackCooldownRemaining > 0)
            attackCooldownRemaining -= Time.deltaTime;
        
        // 2. Logic (Only run if we are NOT currently mid-attack animation)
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

            // Rotate towards player
            if (currentState != State.Idle)
            {
                Vector3 directionToPlayer = (player.position - transform.position).normalized;
                directionToPlayer.y = 0; // Keep rotation flat
                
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
        if (player == null) return;

        // PAUSE PHYSICS if we are animating the attack manually
        if (isAnimatingAttack) 
        {
            rb.linearVelocity = Vector3.zero; 
            return;
        }

        switch (currentState)
        {
            case State.Idle:
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                break;
                
            case State.Chasing:
                Vector3 direction = (player.position - transform.position).normalized;
                direction.y = 0;
                Vector3 moveVelocity = direction * moveSpeed;
                moveVelocity.y = rb.linearVelocity.y;
                rb.linearVelocity = moveVelocity;
                break;
                
            case State.Attacking:
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                
                if (attackCooldownRemaining <= 0)
                {
                    StartCoroutine(PerformAttackLunge());
                }
                break;
        }
    }

    // --- THE ANIMATION LOGIC ---
    IEnumerator PerformAttackLunge()
    {
        isAnimatingAttack = true; 
        attackCooldownRemaining = attackCooldown;

        Vector3 targetDirection = (player.position - transform.position).normalized;
        targetDirection.y = 0; 

        // PHASE 1: WIND UP 
        // We move it back and tilt it up slightly to show it's preparing
        float timer = 0;
        while (timer < windUpTime)
        {
            timer += Time.deltaTime;
            // Move backward slightly
            transform.position -= targetDirection * (Time.deltaTime * 1.5f); 
            // Tilt back slightly (Remove this line if it looks weird on your model)
            transform.Rotate(-50f * Time.deltaTime, 0, 0); 
            yield return null;
        }

        // PHASE 2: THE LUNGE
        timer = 0;
        // Snap rotation to face target perfectly before launching
        transform.rotation = Quaternion.LookRotation(targetDirection); 
        
        while (timer < lungeTime)
        {
            timer += Time.deltaTime;
            // Move forward VERY fast
            float speed = lungeDistance / lungeTime;
            transform.position += targetDirection * (speed * Time.deltaTime);
            yield return null;
        }

        // PHASE 3: DAMAGE
        DealDamage();

        // PHASE 4: RECOVERY
        // Reset rotation to be flat again
        Vector3 flatForward = transform.forward;
        flatForward.y = 0;
        transform.rotation = Quaternion.LookRotation(flatForward);

        yield return new WaitForSeconds(recoverTime);

        // Unlock movement
        isAnimatingAttack = false;
    }
    
    private void DealDamage()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Health playerHealth = hit.GetComponent<Health>(); 
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log("Enemy hit the player!");
                }
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}