using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DeadLockEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 100f;

    private float currentHealth;
    private DeadLockEnemy partner;
    private DeadLockPairController pairCtrl;
    private Rigidbody rb;
    private Transform player;
    private float orbitAngle;
    private bool isDead;
    private LineRenderer chainLine;
    private Renderer bodyRenderer;
    private static readonly HashSet<DeadLockPairController> livePairs = new HashSet<DeadLockPairController>();

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    public static DeadLockPairController SpawnPair(Vector3 center, Transform parent, GameObject prefab)
    {
        GameObject aObj = Object.Instantiate(prefab, center + Vector3.left * 2f, Quaternion.identity, parent);
        GameObject bObj = Object.Instantiate(prefab, center + Vector3.right * 2f, Quaternion.identity, parent);
        aObj.SetActive(true);
        bObj.SetActive(true);
        DeadLockEnemy a = aObj.GetComponent<DeadLockEnemy>();
        DeadLockEnemy b = bObj.GetComponent<DeadLockEnemy>();
        var ctrl = new DeadLockPairController(a, b);
        a.Bind(ctrl, b);
        b.Bind(ctrl, a);
        livePairs.Add(ctrl);
        return ctrl;
    }

    public void Bind(DeadLockPairController ctrl, DeadLockEnemy other)
    {
        pairCtrl = ctrl;
        partner = other;
        currentHealth = maxHealth;
    }

    public void InitHealth(float hp)
    {
        maxHealth = hp;
        currentHealth = hp;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        bodyRenderer = GetComponentInChildren<Renderer>();
        chainLine = gameObject.AddComponent<LineRenderer>();
        chainLine.positionCount = 2;
        chainLine.startWidth = 0.08f;
        chainLine.endWidth = 0.08f;
        chainLine.material = new Material(Shader.Find("Sprites/Default"));
        chainLine.startColor = chainLine.endColor = new Color(0.4f, 0.8f, 1f);
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        EnemyHealthBar.Attach(transform, this);
        orbitAngle = GetInstanceID() % 2 == 0 ? 0f : Mathf.PI;
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || partner == null) return;
        chainLine.SetPosition(0, transform.position + Vector3.up);
        chainLine.SetPosition(1, partner.transform.position + Vector3.up);
        if (pairCtrl != null && pairCtrl.VulnerableFlash)
            if (bodyRenderer != null) bodyRenderer.material.color = Color.white;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || partner == null) return;
        Vector3 center = (transform.position + partner.transform.position) * 0.5f;
        orbitAngle += Time.fixedDeltaTime * 0.8f;
        Vector3 offset = new Vector3(Mathf.Cos(orbitAngle), 0f, Mathf.Sin(orbitAngle)) * 2.5f;
        rb.MovePosition(Vector3.Lerp(transform.position, center + offset, 0.12f));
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
        Vector3 lastPos = transform.position;
        pairCtrl?.OnMemberDied(this, lastPos);
        if (pairCtrl != null && pairCtrl.BothDead)
        {
            EnemyEvents.RaiseEnemyKilled(gameObject);
            livePairs.Remove(pairCtrl);
        }
        Destroy(gameObject);
    }
}

public class DeadLockPairController
{
    public DeadLockEnemy A { get; }
    public DeadLockEnemy B { get; }
    public bool VulnerableFlash { get; private set; }
    public bool BothDead => (A == null || A.IsDead) && (B == null || B.IsDead);
    private float firstDeathTime = -1f;
    private bool sameFrameKill;
    private MonoBehaviour coroutineHost;

    public DeadLockPairController(DeadLockEnemy a, DeadLockEnemy b)
    {
        A = a; B = b;
        coroutineHost = a;
    }

    private Vector3 pendingRespawnPos;
    private GameObject pendingPrefab;

    public void OnMemberDied(DeadLockEnemy dead, Vector3 lastPos)
    {
        DeadLockEnemy survivor = dead == A ? B : A;
        if (survivor == null || survivor.IsDead)
        {
            sameFrameKill = true;
            EnemyEvents.RaiseEnemyKilled(dead.gameObject);
            return;
        }

        if (firstDeathTime < 0f)
        {
            firstDeathTime = Time.time;
            pendingRespawnPos = lastPos;
            pendingPrefab = dead.gameObject;
            VulnerableFlash = true;
            coroutineHost.StartCoroutine(RespawnRoutine(survivor));
        }
    }

    private IEnumerator RespawnRoutine(DeadLockEnemy survivor)
    {
        yield return new WaitForSeconds(EnemyConfig.DeadLockRespawnWindow);
        VulnerableFlash = false;
        if (sameFrameKill || survivor == null || survivor.IsDead) yield break;

        Transform parent = survivor.transform.parent;
        GameObject revived = Object.Instantiate(pendingPrefab, pendingRespawnPos, Quaternion.identity, parent);
        DeadLockEnemy newEnemy = revived.GetComponent<DeadLockEnemy>();
        DeadLockEnemy template = pendingPrefab != null ? pendingPrefab.GetComponent<DeadLockEnemy>() : null;
        if (newEnemy != null)
        {
            float baseHp = template != null ? template.MaxHealth : 100f;
            newEnemy.InitHealth(baseHp * EnemyConfig.DeadLockRespawnHpPercent);
            newEnemy.Bind(this, survivor);
            survivor.Bind(this, newEnemy);
            RoomEnemyLink link = survivor.GetComponent<RoomEnemyLink>();
            if (link != null && link.OwnerRoom != null)
                link.OwnerRoom.RegisterEnemy(revived);
        }
        firstDeathTime = -1f;
    }
}
