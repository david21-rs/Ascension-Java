using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Image healthBarFill; // Reference to the Green bar
    [SerializeField] private Health playerHealth; // Reference to the Player's health script

    void Start()
    {
        // 1. If we didn't drag the player in manually, try to find them
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
            }
        }

        // 2. Subscribe to the event. 
        // "When health changes, run the UpdateHealthBar function."
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(UpdateHealthBar);
        }
    }

    // This function runs automatically whenever the player takes damage or heals
    public void UpdateHealthBar(float healthPercentage)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = healthPercentage;
        }
    }
}