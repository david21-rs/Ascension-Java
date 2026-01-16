using UnityEngine;
using System.Collections; // Required for Coroutines

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Renderer modelRenderer; // The 3D mesh to change color
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    private Material targetMaterial;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Start()
    {
        // 1. Setup references
        if (modelRenderer == null)
            modelRenderer = GetComponentInChildren<Renderer>();

        // 2. Grab the material and save the original color
        if (modelRenderer != null)
        {
            targetMaterial = modelRenderer.material; // Gets a copy of the material
            originalColor = targetMaterial.color;
        }

        // 3. Listen for damage
        Health health = GetComponent<Health>();
        if (health != null)
        {
            health.OnHealthChanged.AddListener(OnTakeDamage);
        }
    }

    // We only care that damage happened, we ignore the float value here
    void OnTakeDamage(float healthPercent)
    {
        Flash();
    }

    void Flash()
    {
        // If already flashing, stop the old one to restart
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        // Swap to flash color
        if (targetMaterial != null)
        {
            targetMaterial.color = flashColor;
            
            // Wait for a fraction of a second
            yield return new WaitForSeconds(flashDuration);

            // Return to normal
            targetMaterial.color = originalColor;
        }
    }
}