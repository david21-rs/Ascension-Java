using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// ConcurrentModificationEnemy: shared mutable state represented as clones.
[RequireComponent(typeof(Rigidbody))]
public class ConcurrentModificationEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Clones")]
    [SerializeField] private int cloneCount = 3;
    [SerializeField] private float spawnRadius = 3f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float chaseRange = 12f;
    [SerializeField] private float rotationSpeed = 360f;

    [Header("Attack Settings")]
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private float attackCooldown = 2f;

    [Header("Animation Settings")]
    [SerializeField] private float windUpTime = 0.4f;     
    [SerializeField] private float lungeTime = 0.15f;      
    [SerializeField] private float lungeDistance = 3.0f;  
    [SerializeField] private float recoverTime = 0.8f;

    [Header("Shuffle")]
    [SerializeField] private float shuffleCooldown = 0.5f;

    [Header("Visuals")]
    [SerializeField] private Color damageFlashColor = Color.yellow;
    [SerializeField] private Color invulnerableColor = Color.cyan;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private float attackCooldownRemaining;
    private float lastShuffleTime;
    private bool isDead;
    private bool isAnimatingAttack = false;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    // The dictionary that remembers every piece's color
    private Dictionary<Renderer, Color> originalColors = new Dictionary<Renderer, Color>();

    private List<CMClone> clones = new List<CMClone>();
    private List<Transform> allEntities = new List<Transform>();

    void Awake() 
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        rb.mass = 100f; 
        rb.linearDamping = 5f; 
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {
        currentHealth = maxHealth;

        // Safely map the Head and Body to their original colors
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r != null) originalColors[r] = r.material.color;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        allEntities.Add(transform);
        SpawnClones();
        AssignRealCopy();
        EnemyHealthBar.Attach(transform, this);
    }

    private void AssignRealCopy()
    {
        allEntities.RemoveAll(t => t == null);
        if (allEntities.Count == 0) return;

        foreach (Transform entity in allEntities)
        {
            if (entity == null) continue;
            RealEnemyMarker[] existing = entity.GetComponents<RealEnemyMarker>();
            foreach (RealEnemyMarker marker in existing)
                Destroy(marker);
        }

        int realIndex = Random.Range(0, allEntities.Count);
        for (int i = 0; i < allEntities.Count; i++)
        {
            if (allEntities[i] == null) continue;
            RealEnemyMarker marker = allEntities[i].gameObject.AddComponent<RealEnemyMarker>();
            marker.IsReal = i == realIndex;
        }
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        clones.RemoveAll(c => c == null);

        if (player == null || isDead) return;
        if (attackCooldownRemaining > 0) attackCooldownRemaining -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (player == null || isDead || isAnimatingAttack) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= attackRange && attackCooldownRemaining <= 0)
        {
            StartCoroutine(PerformAttackLunge());
            return;
        }

        if (dist <= chaseRange)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            dir.y = 0;
            Vector3 vel = CharacterMovementHelper.FlatVelocity(dir * moveSpeed);
            rb.linearVelocity = vel;

            if (dir.magnitude > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
            }
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    private void SpawnClones()
    {
        RoomEnemyLink roomLink = GetComponent<RoomEnemyLink>();
        Room ownerRoom = roomLink != null ? roomLink.OwnerRoom : null;

        for (int i = 0; i < cloneCount; i++)
        {
            Vector2 rand = Random.insideUnitCircle;
            if (rand.sqrMagnitude < 0.0001f)
                rand = Vector2.right;
            rand = rand.normalized * spawnRadius;
            Vector3 desired = transform.position + new Vector3(rand.x, 0f, rand.y);

            Vector3 spawnPos = desired;
            if (ownerRoom != null)
                ownerRoom.TryGetValidatedSpawnNear(desired, spawnRadius, out spawnPos);
            else if (!SpawnValidator.IsWalkableWorld(desired))
                continue;

            GameObject cloneObj = Instantiate(gameObject, spawnPos, transform.rotation, ownerRoom != null ? ownerRoom.transform : transform.parent);

            ConcurrentModificationEnemy extraScript = cloneObj.GetComponent<ConcurrentModificationEnemy>();
            if (extraScript != null) Destroy(extraScript);

            cloneObj.tag = "Enemy";
            cloneObj.layer = gameObject.layer;

            foreach (RoomEnemyLink stale in cloneObj.GetComponents<RoomEnemyLink>())
                Destroy(stale);

            RoomEnemyLink cloneLink = cloneObj.AddComponent<RoomEnemyLink>();
            if (ownerRoom != null)
                cloneLink.Bind(ownerRoom, countsForClearGate: false);

            CMClone clone = cloneObj.AddComponent<CMClone>();
            clone.Init(this, moveSpeed, rotationSpeed, invulnerableColor, windUpTime, lungeTime, lungeDistance, recoverTime);

            clones.Add(clone);
            allEntities.Add(cloneObj.transform);
        }
    }

    public void OnCloneHit() => Shuffle();

    private void Shuffle()
    {
        if (Time.time - lastShuffleTime < shuffleCooldown || isDead) return;
        lastShuffleTime = Time.time;

        allEntities.RemoveAll(t => t == null);

        List<Vector3> positions = new List<Vector3>();
        foreach (Transform t in allEntities) positions.Add(t.position);

        for (int i = positions.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Vector3 tmp = positions[i];
            positions[i] = positions[j];
            positions[j] = tmp;
        }

        for (int i = 0; i < allEntities.Count; i++)
        {
            if (allEntities[i] != null) allEntities[i].position = positions[i];
        }

        if (Random.value < 0.5f)
            AssignRealCopy();
    }

    private IEnumerator PerformAttackLunge()
    {
        isAnimatingAttack = true;
        attackCooldownRemaining = attackCooldown;
        rb.linearVelocity = Vector3.zero;

        AttackTelegraph.Show(transform.position, attackRadius, windUpTime);

        foreach (CMClone clone in clones)
        {
            if (clone != null) clone.TriggerFakeAttack();
        }

        Vector3 targetDirection = GetFlatDirectionTo(player.position);
        if (targetDirection.sqrMagnitude < 0.0001f)
            targetDirection = transform.forward;

        Quaternion baseRot = Quaternion.LookRotation(targetDirection);
        float lockedY = rb.position.y;
        Vector3 startPos = rb.position;
        Vector3 windUpPos = startPos - (targetDirection * 1.5f);
        windUpPos.y = lockedY;
        
        Quaternion windUpRot = baseRot * Quaternion.Euler(-30f, 0, 0); 
        Quaternion lungeRot = baseRot * Quaternion.Euler(45f, 0, 0); 

        float timer = 0;
        while (timer < windUpTime)
        {
            timer += Time.deltaTime;
            float t = timer / windUpTime;
            Vector3 pos = Vector3.Lerp(startPos, windUpPos, t);
            pos.y = lockedY;
            CharacterMovementHelper.MoveRigidbodyFlat(rb, pos);
            transform.rotation = Quaternion.Slerp(baseRot, windUpRot, t);
            yield return null;
        }

        timer = 0;
        Vector3 lungeTargetPos = windUpPos + (targetDirection * lungeDistance);
        lungeTargetPos.y = lockedY;
        
        while (timer < lungeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lungeTime;
            Vector3 pos = Vector3.Lerp(windUpPos, lungeTargetPos, t);
            pos.y = lockedY;
            CharacterMovementHelper.MoveRigidbodyFlat(rb, pos);
            transform.rotation = Quaternion.Slerp(windUpRot, lungeRot, t);
            yield return null;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, attackRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target != null)
                {
                    target.TakeDamage(attackDamage);
                    CombatTextManager.ShowAttackName(transform.position, "MODIFY");
                }
            }
        }

        timer = 0;
        while (timer < recoverTime)
        {
            timer += Time.deltaTime;
            float t = timer / recoverTime;
            transform.rotation = Quaternion.Slerp(lungeRot, baseRot, t);
            yield return null;
        }

        isAnimatingAttack = false;
    }

    public void TakeDamage(float damageAmount)
    {
        RealEnemyMarker marker = GetComponent<RealEnemyMarker>();
        if (marker != null && !marker.IsReal)
        {
            StartCoroutine(FlashRoutine());
            OnCloneHit();
            CombatTextManager.ShowAttackName(transform.position, "FAKE");
            return;
        }

        ApplyDamage(damageAmount);
    }

    internal void ApplyDamage(float damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);

        if (gameObject.activeInHierarchy)
            StartCoroutine(FlashRoutine());

        Shuffle();

        if (currentHealth <= 0f) Die();
    }

    private IEnumerator FlashRoutine()
    {
        SetColor(damageFlashColor);
        yield return new WaitForSeconds(0.1f);
        RestoreOriginalColors();
    }

    private void SetColor(Color color)
    {
        foreach (var kvp in originalColors)
        {
            if (kvp.Key != null) kvp.Key.material.color = color;
        }
    }

    // Restores each mapped mesh piece to its stored original color.
    private void RestoreOriginalColors()
    {
        foreach (var kvp in originalColors)
        {
            if (kvp.Key != null) kvp.Key.material.color = kvp.Value;
        }
    }

    public static Vector3 GetFlatDirectionTo(Vector3 targetPosition, Transform from)
    {
        Vector3 dir = targetPosition - from.position;
        dir.y = 0f;
        return dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.zero;
    }

    private Vector3 GetFlatDirectionTo(Vector3 targetPosition) => GetFlatDirectionTo(targetPosition, transform);

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        EnemyEvents.RaiseEnemyKilled(gameObject);
        clones.RemoveAll(c => c == null);
        foreach (CMClone clone in clones)
            if (clone != null) Destroy(clone.gameObject);
        clones.Clear();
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

// CMClone helper for fake lunge attacks.
public class CMClone : MonoBehaviour, IDamageable
{
    private ConcurrentModificationEnemy parent;
    private Rigidbody rb;
    private Transform player;
    
    private float moveSpeed;
    private float rotationSpeed;
    private Color invulnerableColor;
    
    private float windUpTime, lungeTime, lungeDistance, recoverTime;
    private bool isFakeAttacking = false;

    private Dictionary<Renderer, Color> originalColors = new Dictionary<Renderer, Color>();

    public ConcurrentModificationEnemy ParentEnemy => parent;

    public void Init(ConcurrentModificationEnemy parentEnemy, float speed, float rotSpeed, Color invulColor, 
                     float windUp, float lunge, float lungeDist, float recover)
    {
        parent = parentEnemy;
        moveSpeed = speed;
        rotationSpeed = rotSpeed;
        invulnerableColor = invulColor;
        
        windUpTime = windUp;
        lungeTime = lunge;
        lungeDistance = lungeDist;
        recoverTime = recover;

        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.mass = 100f;
            rb.linearDamping = 5f;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r != null) originalColors[r] = r.material.color;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (player == null || parent == null || isFakeAttacking || rb == null) return;

        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        
        Vector3 vel = CharacterMovementHelper.FlatVelocity(dir * moveSpeed);
        rb.linearVelocity = vel;

        if (dir.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
        }
    }

    public void TriggerFakeAttack()
    {
        if (gameObject.activeInHierarchy) StartCoroutine(FakeAttackRoutine());
    }

    private IEnumerator FakeAttackRoutine()
    {
        isFakeAttacking = true;
        if (rb != null) rb.linearVelocity = Vector3.zero;

        Vector3 targetDirection = ConcurrentModificationEnemy.GetFlatDirectionTo(player.position, transform);
        if (targetDirection.sqrMagnitude < 0.0001f)
            targetDirection = transform.forward;

        Quaternion baseRot = Quaternion.LookRotation(targetDirection);
        float lockedY = rb != null ? rb.position.y : transform.position.y;
        Vector3 startPos = rb != null ? rb.position : transform.position;
        Vector3 windUpPos = startPos - (targetDirection * 1.5f);
        windUpPos.y = lockedY;
        
        Quaternion windUpRot = baseRot * Quaternion.Euler(-30f, 0, 0); 
        Quaternion lungeRot = baseRot * Quaternion.Euler(45f, 0, 0); 

        float timer = 0;
        while (timer < windUpTime)
        {
            timer += Time.deltaTime;
            float t = timer / windUpTime;
            Vector3 pos = Vector3.Lerp(startPos, windUpPos, t);
            pos.y = lockedY;
            if (rb != null) CharacterMovementHelper.MoveRigidbodyFlat(rb, pos);
            else transform.position = pos;
            transform.rotation = Quaternion.Slerp(baseRot, windUpRot, t);
            yield return null;
        }

        timer = 0;
        Vector3 lungeTargetPos = windUpPos + (targetDirection * lungeDistance);
        lungeTargetPos.y = lockedY;
        
        while (timer < lungeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lungeTime;
            Vector3 pos = Vector3.Lerp(windUpPos, lungeTargetPos, t);
            pos.y = lockedY;
            if (rb != null) CharacterMovementHelper.MoveRigidbodyFlat(rb, pos);
            else transform.position = pos;
            transform.rotation = Quaternion.Slerp(windUpRot, lungeRot, t);
            yield return null;
        }

        timer = 0;
        while (timer < recoverTime)
        {
            timer += Time.deltaTime;
            float t = timer / recoverTime;
            transform.rotation = Quaternion.Slerp(lungeRot, baseRot, t);
            yield return null;
        }

        isFakeAttacking = false;
    }

    public void TakeDamage(float damageAmount)
    {
        if (parent == null || parent.IsDead) return;

        RealEnemyMarker marker = GetComponent<RealEnemyMarker>();
        if (marker != null && !marker.IsReal)
        {
            StartCoroutine(FlashRoutine());
            parent.OnCloneHit();
            CombatTextManager.ShowAttackName(transform.position, "FAKE");
            return;
        }

        parent.ApplyDamage(damageAmount);
    }

    private IEnumerator FlashRoutine()
    {
        SetColor(invulnerableColor);
        yield return new WaitForSeconds(0.1f);
        SetColorToOriginal(); 
    }

    private void SetColor(Color color)
    {
        foreach (var kvp in originalColors)
        {
            if (kvp.Key != null) kvp.Key.material.color = color;
        }
    }

    private void SetColorToOriginal()
    {
        foreach (var kvp in originalColors)
        {
            if (kvp.Key != null) kvp.Key.material.color = kvp.Value;
        }
    }
}