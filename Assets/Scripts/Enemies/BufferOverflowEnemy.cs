// Enemy that leaves damaging corruption tiles on the floor as it moves.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class BufferOverflowEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float trailDps = 8f;
    [SerializeField] private float contactDamage = 10f;

    private float currentHealth;
    private Rigidbody rb;
    private Transform player;
    private float trailTimer;
    private bool isDead;
    private bool trailFreezes;
    private readonly List<CorruptionTile> tiles = new List<CorruptionTile>();
    private bool criticalOverflow;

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
        EnemyHealthBar.Attach(transform, this);
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead) return;

        float hpPct = currentHealth / maxHealth;
        if (hpPct <= 0.5f && !trailFreezes)
        {
            trailFreezes = true;
            moveSpeed *= 1.4f;
            ClearCorruption();
        }
        if (hpPct <= 0.2f && !criticalOverflow)
            StartCoroutine(CriticalOverflowRoutine());

        trailTimer -= Time.deltaTime;
        if (trailTimer <= 0f)
        {
            trailTimer = EnemyConfig.BufferOverflowTrailInterval;
            PlaceTrailTile(hpPct <= 0.5f);
        }

        CleanupTiles();
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || player == null) return;

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        rb.linearVelocity = dir.normalized * moveSpeed;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir.normalized);

        if (player != null && dir.magnitude < 1.5f)
            player.GetComponent<IDamageable>()?.TakeDamage(contactDamage * Time.fixedDeltaTime);
    }

    private void PlaceTrailTile(bool wide)
    {
        Vector3 pos = transform.position;
        PlaceTileAt(pos);
        if (wide)
        {
            PlaceTileAt(pos + Vector3.right);
            PlaceTileAt(pos + Vector3.left);
            PlaceTileAt(pos + Vector3.forward);
            PlaceTileAt(pos + Vector3.back);
        }
    }

    private void PlaceTileAt(Vector3 worldPos)
    {
        GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tile.transform.position = new Vector3(worldPos.x, 0.12f, worldPos.z);
        tile.transform.localScale = new Vector3(1.2f, 0.05f, 1.2f);
        tile.GetComponent<Renderer>().material.color = new Color(0.7f, 0.1f, 0.35f, 0.85f);
        BoxCollider col = tile.GetComponent<BoxCollider>();
        col.isTrigger = true;

        var ct = tile.AddComponent<CorruptionTile>();
        ct.Init(trailDps, EnemyConfig.BufferOverflowTrailLifetime, trailFreezes);
        tiles.Add(ct);
    }

    private void CleanupTiles()
    {
        tiles.RemoveAll(t => t == null);
    }

    private void ClearCorruption()
    {
        foreach (CorruptionTile t in tiles)
            if (t != null) Destroy(t.gameObject);
        tiles.Clear();
    }

    private IEnumerator CriticalOverflowRoutine()
    {
        criticalOverflow = true;
        float elapsed = 0f;
        RoomEnemyLink link = GetComponent<RoomEnemyLink>();
        Room room = link != null ? link.OwnerRoom : null;
        Vector3 center = room != null ? room.transform.position : transform.position;
        float radius = 12f;

        while (elapsed < EnemyConfig.BufferOverflowCriticalFillDuration && !isDead)
        {
            elapsed += 0.5f;
            float t = elapsed / EnemyConfig.BufferOverflowCriticalFillDuration;
            float spiralAngle = t * Mathf.PI * 8f;
            float r = radius * (1f - t);
            Vector3 pos = center + new Vector3(Mathf.Cos(spiralAngle), 0f, Mathf.Sin(spiralAngle)) * r;

            if (player != null && Vector3.Distance(pos, player.position) > 1.5f)
                PlaceTileAt(pos);

            yield return new WaitForSeconds(0.5f);
        }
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
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
}

public class CorruptionTile : MonoBehaviour
{
    private float dps;
    private float lifetime;
    private bool freezes;
    private float timer;

    public void Init(float damagePerSecond, float life, bool freezePlayer)
    {
        dps = damagePerSecond;
        lifetime = life;
        freezes = freezePlayer;
        Destroy(gameObject, life);
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        IDamageable d = other.GetComponent<IDamageable>();
        d?.TakeDamage(dps * Time.deltaTime);
        if (freezes && other.TryGetComponent<IStunnable>(out var stun) && timer <= 0f)
        {
            stun.ApplyStun(1f);
            timer = 2f;
        }
    }

    void Update() => timer -= Time.deltaTime;
}
