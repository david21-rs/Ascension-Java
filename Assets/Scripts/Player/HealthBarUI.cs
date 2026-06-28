// Keeps the HUD health bar fill in sync with the player's Health component.

using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Health playerHealth;

    void Start()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerHealth = player.GetComponent<Health>();
        }

        if (playerHealth != null)
            playerHealth.OnHealthChanged.AddListener(UpdateHealthBar);
    }

    public void UpdateHealthBar(float healthPercentage)
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = healthPercentage;
    }
}
