// Fragile ghost enemy that splits on death and stuns when touched.
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class NullPointerEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [Header("Enemy Stats")]
    [SerializeField] private float maxHealth = 30f;
    private float currentHealth;

    [Header("Movement Settings")]
    [SerializeField] private float driftSpeed = 2f;
    [SerializeField] private float directionChangeInterval = 3f;

    [Header("Mechanic Settings")]
    [SerializeField] private float stunDuration = 2f;
    [SerializeField] private int splitCount = 2;
    [SerializeField] private float minimumSizeToSplit = 0.3f;

    [Header("Visuals & Glitch Animation")]
    [SerializeField] private float glitchSpeed = 10f;
    [SerializeField] private float minAlpha = 0.25f;
    [SerializeField] private float maxAlpha = 0.25f;
    [SerializeField] private Color damageFlashColor = Color.yellow;
    [SerializeField] private float flashDuration = 0.1f;

    private Rigidbody rb;
    private Vector3 driftDirection;
    private Material enemyMaterial;
    private Color baseColor;
    private bool isFlashing;
    private bool canSplit = true;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;

        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 1f;

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            enemyMaterial = rend.material;
            baseColor = enemyMaterial.color;
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        EnemyHealthBar.Attach(transform, this);
        StartCoroutine(ChangeDriftDirectionRoutine());
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (enemyMaterial != null)
        {
            float noise = Mathf.PerlinNoise(Time.time * glitchSpeed, transform.position.x);
            float currentAlpha = Mathf.Lerp(minAlpha, maxAlpha, noise);
            Color colorToApply = isFlashing ? damageFlashColor : baseColor;
            colorToApply.a = currentAlpha;
            enemyMaterial.color = colorToApply;
        }
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        rb.AddForce(driftDirection * driftSpeed, ForceMode.Acceleration);
    }

    private IEnumerator ChangeDriftDirectionRoutine()
    {
        while (true)
        {
            Vector2 randomDir = Random.insideUnitCircle.normalized;
            driftDirection = new Vector3(randomDir.x, 0, randomDir.y);
            yield return new WaitForSeconds(directionChangeInterval);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerMovement movement = collision.gameObject.GetComponent<PlayerMovement>();
        if (movement != null && movement.IsDashing()) return;

        if (collision.gameObject.TryGetComponent<IStunnable>(out var stunnable))
            stunnable.ApplyStun(stunDuration);

        CombatTextManager.ShowAttackName(transform.position, "NULL!");
    }

    public void TakeDamage(float damageAmount)
    {
        StunNearbyPlayer();
        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (canSplit && transform.localScale.x > minimumSizeToSplit)
        {
            SplitEnemy();
        }
        else
        {
            TriggerFlash();
        }
    }

    private void StunNearbyPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) return;
        if (Vector3.Distance(transform.position, p.transform.position) > 4f) return;
        if (p.TryGetComponent<IStunnable>(out var stunnable))
        {
            stunnable.ApplyStun(stunDuration);
            CombatTextManager.ShowAttackName(transform.position, "NullPointerException");
        }
    }

    public void TriggerFlash()
    {
        if (gameObject.activeInHierarchy) StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        isFlashing = true;
        yield return new WaitForSeconds(flashDuration);
        isFlashing = false;
    }

    public void InitializeSplit(float health, float size)
    {
        currentHealth = health;
        maxHealth = health;
        transform.localScale = Vector3.one * size;
        canSplit = false;
    }

    private void SplitEnemy()
    {
        float splitHealth = currentHealth / splitCount;
        float newSize = transform.localScale.x * EnemyConfig.NullPointerSplitScale;
        Transform roomParent = transform.parent;
        RoomEnemyLink link = GetComponent<RoomEnemyLink>();
        Room ownerRoom = link != null ? link.OwnerRoom : null;

        for (int i = 0; i < splitCount; i++)
        {
            Vector3 desired = transform.position + Random.insideUnitSphere * 0.5f;
            desired.y = transform.position.y;

            Vector3 spawnPos = desired;
            if (ownerRoom != null)
                ownerRoom.TryGetValidatedSpawnNear(desired, 2.5f, out spawnPos);
            else if (!SpawnValidator.IsWalkableWorld(desired))
                continue;

            GameObject clone = Instantiate(gameObject, spawnPos, Quaternion.identity, roomParent);
            clone.transform.localScale = new Vector3(newSize, newSize, newSize);

            NullPointerEnemy cloneScript = clone.GetComponent<NullPointerEnemy>();
            if (cloneScript != null)
            {
                cloneScript.InitializeSplit(splitHealth, newSize);
                cloneScript.TriggerFlash();
            }

            RoomEnemyLink ownerLink = GetComponent<RoomEnemyLink>();
            if (ownerLink != null && ownerLink.OwnerRoom != null)
                ownerLink.OwnerRoom.RegisterEnemy(clone);
        }

        DieWithoutEvent();
    }

    private void Die()
    {
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }

    private void DieWithoutEvent()
    {
        Destroy(gameObject);
    }
}
