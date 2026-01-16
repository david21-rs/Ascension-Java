using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool isPlayer = false;
    
    public UnityEvent OnDeath;
    public UnityEvent<float> OnHealthChanged;
    
    private float currentHealth;
    
    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }
    
    public void TakeDamage(float damage)
    {
        // Check invincibility
        if (isPlayer)
        {
            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null && movement.IsDashing())
                return; // Invincible during dash
        }
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(maxHealth, currentHealth);
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }
    
    private void Die()
    {
        OnDeath?.Invoke();
        
        if (isPlayer)
        {
            Debug.Log("Player died!");
            // Handle player death
        }
        else
        {
            // Enemy death
            Destroy(gameObject);
        }
    }
    
    public float GetHealthPercent() => currentHealth / maxHealth;
}