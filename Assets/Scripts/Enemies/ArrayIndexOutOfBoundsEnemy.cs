// Segmented snake enemy that charges along bad array indices.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class ArrayIndexOutOfBoundsEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float segmentHealth = 25f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float contactDamage = 25f;

    private readonly List<Transform> segments = new List<Transform>();
    private readonly float[] segmentHp = new float[EnemyConfig.ArrayIndexSegmentCount];
    private Rigidbody rb;
    private Transform player;
    private int displayedIndex;
    private bool isCharging;
    private bool isStunned;
    private System.Random roomRng;
    private Vector3 chargeDir;
    private Renderer chargeTint;

    public float HealthPercent
    {
        get
        {
            float total = segmentHealth * EnemyConfig.ArrayIndexSegmentCount;
            float cur = 0f;
            for (int i = 0; i < segmentHp.Length; i++) cur += segmentHp[i];
            return total > 0f ? cur / total : 0f;
        }
    }
    public float CurrentHealth
    {
        get
        {
            float cur = 0f;
            for (int i = 0; i < segmentHp.Length; i++) cur += segmentHp[i];
            return cur;
        }
    }
    public float MaxHealth => segmentHealth * EnemyConfig.ArrayIndexSegmentCount;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        for (int i = 0; i < segmentHp.Length; i++)
            segmentHp[i] = segmentHealth;
    }

    void Start()
    {
        int seed = ProceduralDungeonGenerator.CurrentRunSeed + GetInstanceID();
        roomRng = new System.Random(seed);
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        BuildSegments();
        PickIndex();
        EnemyHealthBar.Attach(transform, this);
    }

    private void BuildSegments()
    {
        for (int i = 0; i < EnemyConfig.ArrayIndexSegmentCount; i++)
        {
            GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seg.transform.SetParent(transform, false);
            seg.transform.localPosition = new Vector3(-i * 1.2f, 0f, 0f);
            seg.transform.localScale = new Vector3(1f, 0.8f, 1f);
            seg.GetComponent<Renderer>().material.color = new Color(0.3f, 0.5f, 0.9f);
            Object.Destroy(seg.GetComponent<Collider>());
            segments.Add(seg.transform);
            segmentHp[i] = segmentHealth;

            GameObject label = new GameObject($"Index_{i}");
            label.transform.SetParent(seg.transform, false);
            label.transform.localPosition = Vector3.up * 0.7f;
        }
    }

    private void PickIndex()
    {
        displayedIndex = roomRng.Next(0, 8);
        CombatTextManager.ShowAttackName(transform.position + Vector3.up, $"[{displayedIndex}]");

        if (displayedIndex >= EnemyConfig.ArrayIndexSegmentCount)
            StartCoroutine(BeginCharge());
        else
            MoveToSegment(displayedIndex);
    }

    private void MoveToSegment(int index)
    {
        if (index < 0 || index >= segments.Count) return;
        Vector3 target = segments[index].position;
        StartCoroutine(ApproachRoutine(target));
    }

    private IEnumerator ApproachRoutine(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 1f && !isCharging)
        {
            if (!GameplayStateManager.CanSimulate()) { yield return null; continue; }
            Vector3 dir = (target - transform.position);
            dir.y = 0f;
            rb.linearVelocity = dir.normalized * moveSpeed;
            yield return new WaitForFixedUpdate();
        }
    }

    private IEnumerator BeginCharge()
    {
        yield return new WaitForSeconds(1f);
        CombatTextManager.ShowAttackName(transform.position, "ArrayIndexOutOfBoundsException");
        isCharging = true;
        chargeDir = player != null
            ? (player.position - transform.position).normalized
            : transform.forward;
        chargeDir.y = 0f;
        if (chargeTint == null) chargeTint = GetComponentInChildren<Renderer>();
        if (chargeTint != null) chargeTint.material.color = Color.red;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isStunned) return;

        if (isCharging)
        {
            rb.linearVelocity = chargeDir * chargeSpeed;
            if (player != null && Vector3.Distance(transform.position, player.position) < 1.5f)
            {
                IDamageable d = player.GetComponent<IDamageable>();
                d?.TakeDamage(contactDamage);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isCharging) return;
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.layer == LayerMask.NameToLayer("Default"))
        {
            chargeDir = Vector3.Reflect(chargeDir, collision.contacts[0].normal);
            chargeDir.y = 0f;
            StartCoroutine(WallStunRoutine());
        }
    }

    private IEnumerator WallStunRoutine()
    {
        isStunned = true;
        isCharging = false;
        rb.linearVelocity = Vector3.zero;
        if (player != null && player.TryGetComponent<IStunnable>(out var stun))
            stun.ApplyStun(EnemyConfig.ArrayIndexWallStunDuration);
        yield return new WaitForSeconds(EnemyConfig.ArrayIndexWallStunDuration);
        isStunned = false;
        PickIndex();
    }

    public void TakeDamage(float damageAmount)
    {
        for (int i = segmentHp.Length - 1; i >= 0; i--)
        {
            if (segmentHp[i] <= 0f) continue;
            segmentHp[i] -= damageAmount;
            CombatTextManager.ShowDamage(segments[i].position, damageAmount);
            if (segmentHp[i] <= 0f)
            {
                segments[i].gameObject.SetActive(false);
                if (AllDead()) Die();
            }
            return;
        }
    }

    private bool AllDead()
    {
        foreach (float hp in segmentHp)
            if (hp > 0f) return false;
        return true;
    }

    private void Die()
    {
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }
}
