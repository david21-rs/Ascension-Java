// Health pool with damage, death, and meta upgrade hooks for player and enemies.
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamageable, IHealthReadable
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool isPlayer = false;

    public UnityEvent OnDeath;
    public UnityEvent<float> OnHealthChanged;

    private float currentHealth;
    private PlayerInventory inventory;
    private PlayerProceduralAnim animScript;
    private PlayerPhysicsController physicsController;

    public float HealthPercent => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Start()
    {
        ApplyMetaBonuses();
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth / maxHealth);

        if (isPlayer)
        {
            inventory = GetComponent<PlayerInventory>();
            animScript = GetComponent<PlayerProceduralAnim>();
            physicsController = GetComponent<PlayerPhysicsController>();
        }
    }

    public void TakeDamage(float damageAmount)
    {
        if (isPlayer)
        {
            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null && movement.IsDashing())
                return;

            damageAmount *= GameSettings.IncomingDamageMultiplier;
            if (inventory != null)
                damageAmount = inventory.ModifyIncomingDamage(damageAmount);

            if (currentHealth - damageAmount <= 0f && inventory != null && inventory.OnWouldDie())
                return;
        }

        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0, currentHealth);

        OnHealthChanged?.Invoke(currentHealth / maxHealth);

        if (isPlayer)
        {
            CombatAudio.PlayPlayerDamaged();
            CombatTextManager.ShowDamage(transform.position, damageAmount, true);
            ScreenShake.AddTrauma(0.12f);
            physicsController?.NotifyPlayerHit();
            if (animScript != null)
                animScript.TriggerHit();
        }

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(maxHealth, currentHealth);
        OnHealthChanged?.Invoke(currentHealth / maxHealth);

        if (isPlayer)
        {
            PlayerHudUI hud = GetComponent<PlayerHudUI>();
            hud?.SnapToCurrentHealth();
            CombatTextManager.Show(transform.position + Vector3.up * 2f, $"+{Mathf.RoundToInt(amount)}", Color.green, CombatTextType.Heal);
        }
    }

    public void SetHealth(float amount)
    {
        currentHealth = Mathf.Clamp(amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    public void ResetToFull()
    {
        ApplyMetaBonuses();
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(1f);
    }

    public void ApplyMetaBonuses()
    {
        if (!isPlayer) return;
        maxHealth = 100f + MetaProgressSave.GetMaxHealthBonus();
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }

    public void IncreaseMaxHealth(float amount)
    {
        if (!isPlayer || amount <= 0f) return;
        maxHealth += amount;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    private void Die()
    {
        OnDeath?.Invoke();

        if (isPlayer)
        {
            if (animScript != null)
                animScript.TriggerDeath();
        }
        else
        {
            EnemyEvents.RaiseEnemyKilled(gameObject);
            Destroy(gameObject);
        }
    }
}
