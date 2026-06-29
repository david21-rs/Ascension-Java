// Grows stack frames until it collapses in a devastating AoE burst.
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StackOverflowEnemy : MonoBehaviour, IHealthReadable
{
    [Header("Stack Settings")]
    [SerializeField] private GameObject framePrefab; 
    [SerializeField] private int maxFrames = 8;
    [SerializeField] private float growthInterval = 3f;
    [SerializeField] private float baseHealth = 100f; 

    [Header("Attack Settings")]
    [SerializeField] private float collapseDamage = 30f;
    [SerializeField] private float collapseRadiusMultiplier = 1.2f; 
    
    [Header("Visuals")]
    [SerializeField] private Color damageColor = Color.yellow;
    [SerializeField] private Color invulnerableColor = Color.gray;

    private List<StackFrame> stack = new List<StackFrame>();
    private float growthTimer;
    private bool isCollapsing = false;
    private float currentBaseHealth;
    private Transform player;
    private float lastHitTime = 0f;

    public float HealthPercent
    {
        get
        {
            float frameWeight = baseHealth / Mathf.Max(1, maxFrames);
            float maxTotal = baseHealth + frameWeight * (maxFrames - 1);
            float currentTotal = currentBaseHealth + frameWeight * Mathf.Max(0, stack.Count - 1);
            return maxTotal > 0f ? currentTotal / maxTotal : 0f;
        }
    }

    public float CurrentHealth
    {
        get
        {
            float frameWeight = baseHealth / Mathf.Max(1, maxFrames);
            return currentBaseHealth + frameWeight * Mathf.Max(0, stack.Count - 1);
        }
    }

    public float MaxHealth
    {
        get
        {
            float frameWeight = baseHealth / Mathf.Max(1, maxFrames);
            return baseHealth + frameWeight * (maxFrames - 1);
        }
    }

    public float GetBarHeightOffset() => 2.5f + stack.Count * 0.85f;

    void Awake()
    {
        EnsureFramePrefab();
        currentBaseHealth = baseHealth;

        Collider rootCollider = GetComponent<Collider>();
        if (rootCollider != null)
            Destroy(rootCollider);
    }

    void Start()
    {
        currentBaseHealth = baseHealth;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        EnemyHealthBar.Attach(transform, this);
        SpawnFrame();
    }

    void Update()
    {
        if (!GameplayStateManager.CanSimulate()) return;

        if (isCollapsing || stack.Count == 0) return;

        growthTimer += Time.deltaTime;
        if (growthTimer >= growthInterval && stack.Count < maxFrames)
        {
            growthTimer = 0f;
            SpawnFrame();

            if (stack.Count >= maxFrames)
            {
                StartCoroutine(CollapseAttack());
            }
        }
    }

    private void SpawnFrame()
    {
        if (framePrefab == null)
            EnsureFramePrefab();
        if (framePrefab == null) return;

        int index = stack.Count;
        float scale = index == 0 ? 1f : stack[index - 1].transform.localScale.x * EnemyConfig.StackOverflowFrameScaleRatio;
        Vector3 spawnPos = transform.position;

        if (index > 0)
        {
            StackFrame prev = stack[index - 1];
            float heightOffset = (prev.transform.localScale.y / 2f) + (scale / 2f);
            spawnPos = prev.transform.position + new Vector3(0, heightOffset, 0);
        }

        GameObject newFrameObj = Instantiate(framePrefab, spawnPos, transform.rotation, transform);
        newFrameObj.transform.localScale = Vector3.one * scale;
        
        newFrameObj.layer = gameObject.layer;
        newFrameObj.tag = "Enemy";

        StackFrame frameScript = newFrameObj.AddComponent<StackFrame>();
        frameScript.parentEnemy = this;
        frameScript.frameRenderer = newFrameObj.GetComponent<Renderer>();
        frameScript.frameCollider = newFrameObj.GetComponent<Collider>(); 

        stack.Add(frameScript);
    }

    public void OnFrameDamaged(StackFrame frame, float damage)
    {
        if (isCollapsing || Time.time - lastHitTime < 0.1f) return;
        lastHitTime = Time.time;
        CombatTextManager.ShowDamage(frame.transform.position, damage);

        if (player == null) return;
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (distToPlayer < 3.5f) 
        {
            if (stack.Count > 1) 
            {
                frame.Flash(invulnerableColor);
                StartCoroutine(CollapseAttack());
            }
            else
            {
                currentBaseHealth -= damage;
                frame.Flash(damageColor);
                if (currentBaseHealth <= 0) Die();
            }
            return; 
        }

        StackFrame topFrame = stack[stack.Count - 1];

        if (stack.Count == 1) 
        {
            currentBaseHealth -= damage;
            topFrame.Flash(damageColor);
            if (currentBaseHealth <= 0) Die();
        }
        else
        {
            stack.Remove(topFrame);
            Destroy(topFrame.gameObject);
            growthTimer = 0f; 
        }
    }

    private IEnumerator CollapseAttack()
    {
        isCollapsing = true;
        SetStackColliders(true);

        AttackTelegraph.Show(transform.position, collapseRadiusMultiplier * stack.Count, 1f);

        float wobbleTime = 1f;
        float elapsed = 0f;
        Quaternion startRot = transform.rotation;
        while (elapsed < wobbleTime)
        {
            elapsed += Time.deltaTime;
            float zRot = Mathf.Sin(elapsed * 20f) * 10f; 
            transform.rotation = startRot * Quaternion.Euler(0, 0, zRot);
            yield return null;
        }

        if (player == null) yield break;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        dirToPlayer.y = 0;
        Quaternion targetFallRot = Quaternion.LookRotation(dirToPlayer) * Quaternion.Euler(90, 0, 0);

        float fallTime = 0.2f; 
        elapsed = 0f;
        while (elapsed < fallTime)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Lerp(startRot, targetFallRot, elapsed / fallTime);
            yield return null;
        }

        float towerLength = stack.Count; 
        bool hitRegistered = false;

        for (int i = 0; i <= towerLength; i++)
        {
            Vector3 checkPoint = transform.position + (dirToPlayer * i);
            Debug.DrawRay(checkPoint, Vector3.up * 2f, Color.red, 1f);

            float distanceToPlayer = Vector3.Distance(checkPoint, player.position);
            
            if (distanceToPlayer <= collapseRadiusMultiplier && !hitRegistered)
            {
                IDamageable pDamage = player.GetComponent<IDamageable>();
                if (pDamage != null)
                {
                    pDamage.TakeDamage(collapseDamage);
                    CombatTextManager.ShowAttackName(transform.position, "STACK COLLAPSE");
                    hitRegistered = true;
                }
            }
        }
        
        yield return new WaitForSeconds(1.0f);

        float riseTime = 0.5f;
        elapsed = 0f;
        while (elapsed < riseTime)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Lerp(targetFallRot, startRot, elapsed / riseTime);
            yield return null;
        }
        transform.rotation = startRot;

        SetStackColliders(false);
        isCollapsing = false;
        growthTimer = 0f; 
    }

    private void SetStackColliders(bool isTrigger)
    {
        foreach (var frame in stack)
        {
            if (frame != null && frame.frameCollider != null)
                frame.frameCollider.isTrigger = isTrigger;
        }
    }

    private void Die()
    {
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject);
    }

    private void EnsureFramePrefab()
    {
        if (framePrefab != null) return;

        GameObject template = GameObject.CreatePrimitive(PrimitiveType.Cube);
        template.name = "StackFrameTemplate";
        template.transform.SetParent(transform, false);
        template.SetActive(false);
        framePrefab = template;
    }
}

public class StackFrame : MonoBehaviour, IDamageable
{
    [HideInInspector] public StackOverflowEnemy parentEnemy;
    [HideInInspector] public Renderer frameRenderer;
    [HideInInspector] public Collider frameCollider;
    private Color originalColor;

    void Start()
    {
        if (frameRenderer != null) originalColor = frameRenderer.material.color;
    }

    public void TakeDamage(float damageAmount)
    {
        if (parentEnemy != null) parentEnemy.OnFrameDamaged(this, damageAmount);
    }

    public void Flash(Color color)
    {
        if (gameObject.activeInHierarchy) StartCoroutine(FlashRoutine(color));
    }

    private IEnumerator FlashRoutine(Color color)
    {
        if (frameRenderer != null) frameRenderer.material.color = color;
        yield return new WaitForSeconds(0.1f);
        if (frameRenderer != null) frameRenderer.material.color = originalColor;
    }
}
