// Shielded enemy that needs authorization tokens to damage.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class SecurityExceptionEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 130f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float blastDamage = 20f;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private bool isDead;
    private bool authorized;
    private float authTimer;
    private bool adminOverride;
    private float tokenSpawnTimer;
    private readonly List<GameObject> tokens = new List<GameObject>();
    private GameObject shieldVisual;
    private GameObject authBar;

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

        if (currentHealth / maxHealth < EnemyConfig.SecurityExceptionAdminHpThreshold)
            adminOverride = true;

        if (authorized)
        {
            authTimer -= Time.deltaTime;
            if (authTimer <= 0f)
            {
                authorized = false;
                if (shieldVisual != null) shieldVisual.SetActive(true);
            }
        }

        UpdateShieldFacing();
        tokenSpawnTimer -= Time.deltaTime;
        float interval = adminOverride ? EnemyConfig.SecurityExceptionAdminTokenInterval : EnemyConfig.SecurityExceptionTokenSpawnInterval;
        if (tokenSpawnTimer <= 0f && tokens.Count < EnemyConfig.SecurityExceptionMaxTokens)
        {
            tokenSpawnTimer = interval;
            SpawnToken();
        }

        tokens.RemoveAll(t => t == null);

        if (player != null && !authorized && Vector3.Distance(transform.position, player.position) < 3f)
        {
            Vector3 toPlayer = (player.position - transform.position).normalized;
            if (Vector3.Dot(transform.forward, toPlayer) > 0.5f)
                player.GetComponent<IDamageable>()?.TakeDamage(blastDamage * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null) return;
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        rb.linearVelocity = dir.normalized * moveSpeed;
    }

    private void BuildShield()
    {
        shieldVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shieldVisual.transform.SetParent(transform, false);
        shieldVisual.transform.localPosition = Vector3.up;
        shieldVisual.transform.localScale = new Vector3(2f, 1.2f, 2f);
        Object.Destroy(shieldVisual.GetComponent<Collider>());
        var rend = shieldVisual.GetComponent<Renderer>();
        rend.material.color = new Color(0.9f, 0.2f, 0.15f, 0.95f);
    }

    private void UpdateShieldFacing()
    {
        if (shieldVisual == null || !shieldVisual.activeSelf || player == null) return;

        if (adminOverride)
        {
            shieldVisual.transform.localScale = new Vector3(2.5f, 1.5f, 2.5f);
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.01f)
            shieldVisual.transform.rotation = Quaternion.LookRotation(toPlayer);
    }

    private void SpawnToken()
    {
        Vector2 rand = Random.insideUnitCircle * 4f;
        Vector3 pos = transform.position + new Vector3(rand.x, 0.5f, rand.y);
        GameObject token = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        token.transform.position = pos;
        token.transform.localScale = Vector3.one * 0.5f;
        token.tag = "Enemy";
        token.GetComponent<Renderer>().material.color = Color.yellow;
        var td = token.AddComponent<AuthToken>();
        td.Init(this, 15f);
        tokens.Add(token);
    }

    public void OnTokenKilled()
    {
        authorized = true;
        authTimer = EnemyConfig.SecurityExceptionAuthDuration;
        if (shieldVisual != null) shieldVisual.SetActive(false);
        CombatTextManager.ShowAttackName(transform.position, "AUTHORIZED");
    }

    public void TakeDamage(float damageAmount)
    {
        Vector3? dir = player != null ? (player.position - transform.position) : (Vector3?)null;
        TakeDamageInternal(damageAmount, dir);
    }

    public void TakeDamageInternal(float damageAmount, Vector3? fromDirection)
    {
        if (isDead) return;

        if (!authorized)
        {
            if (!adminOverride && fromDirection.HasValue)
            {
                Vector3 toDamage = fromDirection.Value.normalized;
                Vector3 facing = shieldVisual != null ? shieldVisual.transform.forward : transform.forward;
                if (Vector3.Dot(facing, toDamage) < 0f)
                {
                    CombatTextManager.ShowAttackName(transform.position, "403 FORBIDDEN");
                    return;
                }
            }
            else if (!adminOverride)
                return;
            else if (tokens.Count > 0)
                return;
        }

        currentHealth -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        if (currentHealth <= 0f) Die();
    }

    void IDamageable.TakeDamage(float damageAmount) => TakeDamage(damageAmount);

    private void Die()
    {
        isDead = true;
        foreach (GameObject t in tokens)
            if (t != null) Destroy(t);
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
}

public class AuthToken : MonoBehaviour, IDamageable
{
    private SecurityExceptionEnemy parent;
    private float hp;

    public void Init(SecurityExceptionEnemy owner, float health)
    {
        parent = owner;
        hp = health;
    }

    public void TakeDamage(float damageAmount)
    {
        hp -= damageAmount;
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        if (hp <= 0f)
        {
            parent?.OnTokenKilled();
            Destroy(gameObject);
        }
    }
}
