// Erratic speed and afterimage trail from randomized movement timing.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class RaceConditionEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 80f;
    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private float attackDamage = 14f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float slowFieldRadius = 5f;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private System.Random speedRng;
    private float speedMult = 1f;
    private float speedTimer;
    private bool isDead;
    private bool isAttacking;
    private readonly Vector3[] trailPositions = new Vector3[3];
    private GameObject[] afterimages;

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
        speedRng = new System.Random(GetInstanceID() + Time.frameCount);
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        afterimages = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            afterimages[i] = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            afterimages[i].transform.localScale = Vector3.one * 0.5f;
            Object.Destroy(afterimages[i].GetComponent<Collider>());
            afterimages[i].SetActive(false);
        }
        EnemyHealthBar.Attach(transform, this);
    }

    private bool playerSlowed;

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead) return;

        speedTimer -= Time.deltaTime;
        if (speedTimer <= 0f)
        {
            speedTimer = EnemyConfig.RaceConditionSpeedChangeInterval;
            int roll = speedRng.Next(0, 3);
            speedMult = roll switch { 0 => 5f, 1 => 0f, _ => 1f };
        }

        UpdateAfterimages();
        ApplySlowField();
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null || isAttacking) return;

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        rb.linearVelocity = dir.normalized * baseSpeed * speedMult;

        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir.normalized);

        if (dir.magnitude < attackRange && speedMult > 0f)
            StartCoroutine(DesyncStrike());
    }

    private void UpdateAfterimages()
    {
        for (int i = trailPositions.Length - 1; i > 0; i--)
            trailPositions[i] = trailPositions[i - 1];
        trailPositions[0] = transform.position;

        float[] opacities = { 0.3f, 0.2f, 0.1f };
        for (int i = 0; i < afterimages.Length; i++)
        {
            afterimages[i].SetActive(true);
            afterimages[i].transform.position = trailPositions[i];
            Color c = new Color(0.5f, 0.5f, 0.55f, opacities[i]);
            afterimages[i].GetComponent<Renderer>().material.color = c;
        }
    }

    private void ApplySlowField()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        PlayerMovement move = player.GetComponent<PlayerMovement>();

        if (dist > slowFieldRadius)
        {
            if (playerSlowed && move != null)
            {
                move.ClearExternalSpeedMultiplier();
                playerSlowed = false;
            }
            return;
        }

        if (move != null)
        {
            move.SetExternalSpeedMultiplier(EnemyConfig.RaceConditionSlowFieldMultiplier);
            playerSlowed = true;
        }
    }

    private IEnumerator DesyncStrike()
    {
        isAttacking = true;
        Vector3 animDir = -transform.right;
        CombatTextManager.ShowAttackName(transform.position + animDir, "STRIKE");

        yield return new WaitForSeconds(EnemyConfig.RaceConditionHitboxDelay);

        Vector3 hitDir = transform.right;
        Vector3 hitPos = transform.position + hitDir * 1.5f;
        Collider[] hits = Physics.OverlapSphere(hitPos, attackRange);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                IDamageable d = hit.GetComponent<IDamageable>();
                d?.TakeDamage(attackDamage);
            }
        }
        yield return new WaitForSeconds(0.4f);
        isAttacking = false;
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;
        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        isDead = true;
        foreach (GameObject img in afterimages)
            if (img != null) Destroy(img);
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }

    void OnDisable()
    {
        if (playerSlowed && player != null)
        {
            PlayerMovement move = player.GetComponent<PlayerMovement>();
            move?.ClearExternalSpeedMultiplier();
            playerSlowed = false;
        }
    }
}
