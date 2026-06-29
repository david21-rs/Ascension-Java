// Paired enemies that orbit each other until both are defeated.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DeadLockEnemy : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 100f;

    private float currentHealth;
    private DeadLockEnemy partner;
    private DeadLockPairController pairCtrl;
    private bool orbitPhaseZero;
    internal bool OrbitPhaseZero => orbitPhaseZero;
    private Rigidbody rb;
    private Transform player;
    private bool isDead;
    private LineRenderer chainLine;
    private Renderer bodyRenderer;
    private static readonly HashSet<DeadLockPairController> livePairs = new HashSet<DeadLockPairController>();

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    public static DeadLockPairController SpawnPair(Vector3 center, Transform parent, GameObject prefab, Room room)
    {
        Vector3 posA = center + Vector3.left * EnemyConfig.DeadLockOrbitRadius;
        Vector3 posB = center + Vector3.right * EnemyConfig.DeadLockOrbitRadius;
        posA.y = center.y;
        posB.y = center.y;

        GameObject aObj = Object.Instantiate(prefab, posA, Quaternion.identity, parent);
        GameObject bObj = Object.Instantiate(prefab, posB, Quaternion.identity, parent);
        aObj.SetActive(false);
        bObj.SetActive(false);

        if (room != null)
        {
            room.RegisterEnemy(aObj);
            room.RegisterEnemy(bObj);
        }

        DeadLockEnemy a = aObj.GetComponent<DeadLockEnemy>();
        DeadLockEnemy b = bObj.GetComponent<DeadLockEnemy>();
        var ctrl = new DeadLockPairController(a, b);
        ctrl.SetSpawnContext(center, prefab);
        a.Bind(ctrl, b, phaseZero: true);
        b.Bind(ctrl, a, phaseZero: false);

        aObj.transform.position = room != null ? room.ClampToPlayableArea(posA) : posA;
        bObj.transform.position = room != null ? room.ClampToPlayableArea(posB) : posB;

        aObj.SetActive(true);
        bObj.SetActive(true);
        livePairs.Add(ctrl);
        return ctrl;
    }

    public void Bind(DeadLockPairController ctrl, DeadLockEnemy other, bool phaseZero)
    {
        pairCtrl = ctrl;
        partner = other;
        orbitPhaseZero = phaseZero;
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
        if (rb != null)
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        bodyRenderer = GetComponentInChildren<Renderer>();

        chainLine = GetComponent<LineRenderer>();
        if (chainLine == null)
            chainLine = gameObject.AddComponent<LineRenderer>();

        chainLine.positionCount = 2;
        chainLine.startWidth = 0.08f;
        chainLine.endWidth = 0.08f;
        if (chainLine.material == null)
            chainLine.material = new Material(Shader.Find("Sprites/Default"));
        chainLine.startColor = chainLine.endColor = new Color(0.4f, 0.8f, 1f);
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        EnemyHealthBar.Attach(transform, this);
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || partner == null || chainLine == null) return;
        chainLine.SetPosition(0, transform.position + Vector3.up);
        chainLine.SetPosition(1, partner.transform.position + Vector3.up);
        if (pairCtrl != null && pairCtrl.VulnerableFlash)
            if (bodyRenderer != null) bodyRenderer.material.color = Color.white;
    }

    void FixedUpdate()
    {
        if (!GameplayStateManager.CanSimulate() || isDead || partner == null || pairCtrl == null || rb == null)
            return;

        if (pairCtrl.Leader == this)
            pairCtrl.AdvanceOrbit(Time.fixedDeltaTime);

        Vector3 target = pairCtrl.GetOrbitPosition(this);
        target.y = rb.position.y;

        RoomEnemyLink link = GetComponent<RoomEnemyLink>();
        if (link != null && link.OwnerRoom != null)
            target = link.OwnerRoom.ClampToPlayableArea(target);

        Vector3 next = Vector3.MoveTowards(rb.position, target, EnemyConfig.DeadLockMoveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(next);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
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
    public DeadLockEnemy Leader
    {
        get
        {
            if (A != null && !A.IsDead) return A;
            if (B != null && !B.IsDead) return B;
            return A ?? B;
        }
    }
    public bool VulnerableFlash { get; private set; }
    public bool BothDead => (A == null || A.IsDead) && (B == null || B.IsDead);

    private float firstDeathTime = -1f;
    private bool sameFrameKill;
    private MonoBehaviour coroutineHost;
    private Vector3 orbitCenter;
    private float sharedOrbitAngle;
    private GameObject sourcePrefab;

    private Vector3 pendingRespawnPos;

    public DeadLockPairController(DeadLockEnemy a, DeadLockEnemy b)
    {
        A = a;
        B = b;
        coroutineHost = a;
    }

    public void SetSpawnContext(Vector3 center, GameObject prefab)
    {
        orbitCenter = center;
        sourcePrefab = prefab;
        sharedOrbitAngle = 0f;
    }

    public void AdvanceOrbit(float deltaTime)
    {
        sharedOrbitAngle += deltaTime * EnemyConfig.DeadLockOrbitSpeed;
    }

    public Vector3 GetOrbitPosition(DeadLockEnemy member)
    {
        float phase = member.OrbitPhaseZero ? 0f : Mathf.PI;
        float angle = sharedOrbitAngle + phase;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * EnemyConfig.DeadLockOrbitRadius;
        Vector3 pos = orbitCenter + offset;
        pos.y = orbitCenter.y;
        return pos;
    }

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
            VulnerableFlash = true;
            if (coroutineHost == null || coroutineHost == dead)
                coroutineHost = survivor;
            coroutineHost.StartCoroutine(RespawnRoutine(survivor, dead));
        }
    }

    private IEnumerator RespawnRoutine(DeadLockEnemy survivor, DeadLockEnemy dead)
    {
        yield return new WaitForSeconds(EnemyConfig.DeadLockRespawnWindow);
        VulnerableFlash = false;
        if (sameFrameKill || survivor == null || survivor.IsDead || sourcePrefab == null)
            yield break;

        Transform parent = survivor.transform.parent;
        GameObject revived = Object.Instantiate(sourcePrefab, pendingRespawnPos, Quaternion.identity, parent);
        revived.SetActive(true);
        DeadLockEnemy newEnemy = revived.GetComponent<DeadLockEnemy>();
        if (newEnemy != null)
        {
            float baseHp = sourcePrefab.GetComponent<DeadLockEnemy>()?.MaxHealth ?? 100f;
            bool deadPhase = dead.OrbitPhaseZero;
            newEnemy.InitHealth(baseHp * EnemyConfig.DeadLockRespawnHpPercent);
            newEnemy.Bind(this, survivor, deadPhase);
            survivor.Bind(this, newEnemy, !deadPhase);
            Room room = null;
            RoomEnemyLink link = survivor.GetComponent<RoomEnemyLink>();
            if (link != null)
                room = link.OwnerRoom;
            if (room == null && parent != null)
                room = parent.GetComponentInParent<Room>();
            room?.RegisterEnemy(revived);
        }
        firstDeathTime = -1f;
    }
}
