
// Shared boss behaviour: phases, health bar, voice lines, transition guard.
using UnityEngine;
using System.Collections;

public abstract class BossBase : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] protected string bossName = "Boss";
    [SerializeField] protected string journalId = "boss_unknown";
    [SerializeField] protected float maxHealth = 1000f;

    protected float currentHealth;
    protected int currentPhase = 1;
    protected bool isDead;
    protected bool transitioning;
    protected Transform player;
    protected Rigidbody rb;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public string BossName => bossName;
    public int CurrentPhase => currentPhase;
    public bool IsTransitioning => transitioning;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        EnsureHitCollider();
    }

    private void EnsureHitCollider()
    {
        if (GetComponent<Collider>() != null) return;

        SphereCollider hitbox = gameObject.AddComponent<SphereCollider>();
        hitbox.radius = 1.5f;
        hitbox.center = new Vector3(0f, 1f, 0f);
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        BossHealthBar.Show(this);
        AudioManager.Instance?.PlayMusic(MusicTrack.Boss);
        OnRoomEnter();
        StartCoroutine(BossLoop());
    }

    protected abstract string GetPhaseName();
    protected abstract void OnRoomEnter();
    protected abstract IEnumerator RunPhaseAttacks();
    protected abstract void OnPhaseTransition(int newPhase);
    protected abstract void OnBossDeath();
    protected abstract void OnPlayerDeathVoice();

    private IEnumerator BossLoop()
    {
        while (!isDead)
        {
            if (!GameplayStateManager.CanBossSimulate())
            {
                yield return null;
                continue;
            }
            yield return RunPhaseAttacks();
            yield return new WaitForSeconds(1f);
        }
    }

    protected void CheckPhaseThresholds(float[] thresholds)
    {
        float pct = currentHealth / maxHealth;
        for (int i = thresholds.Length - 1; i >= 0; i--)
        {
            int phase = i + 2;
            if (pct <= thresholds[i] && currentPhase < phase)
            {
                StartCoroutine(TransitionToPhase(phase));
                break;
            }
        }
    }

    protected IEnumerator TransitionToPhase(int newPhase)
    {
        transitioning = true;
        OnPhaseTransition(newPhase);
        currentPhase = newPhase;
        AudioManager.Instance?.PlayBossPhase();
        BossHealthBar.PlayPhaseTransition(this, GetPhaseName());
        yield return new WaitForSecondsRealtime(2f);
        transitioning = false;
        if (currentHealth <= 0f && !isDead)
            Die();
    }

    public virtual void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0f, currentHealth);
        CombatTextManager.ShowDamage(transform.position, damageAmount);
        CombatAudio.PlayEnemyDamaged();
        BossHealthBar.Refresh(this);

        if (currentHealth <= 0f && !transitioning)
            Die();
    }

    public void ResyncHealthBar()
    {
        BossHealthBar.Refresh(this);
    }

    protected virtual void OnDestroy()
    {
        GameplayStateManager.ForceClearWorldPause();
    }

    protected void Die()
    {
        if (isDead) return;
        isDead = true;
        GameplayStateManager.ForceClearWorldPause();
        OnBossDeath();
        BossHealthBar.Hide();
        AudioManager.Instance?.PlayMusic(MusicTrack.Dungeon);
        EnemyEvents.RaiseEnemyKilled(gameObject);
        Destroy(gameObject, 0.5f);
    }

    protected void ShowVoice(string line) => BossHealthBar.ShowSubtitle(line);

    protected Vector3 FlatToPlayer()
    {
        if (player == null) return transform.forward;
        Vector3 d = player.position - transform.position;
        d.y = 0f;
        return d.sqrMagnitude > 0.01f ? d.normalized : transform.forward;
    }
}
