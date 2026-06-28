// Flashes the mesh white briefly when this entity takes damage.

using UnityEngine;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Renderer modelRenderer;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    private Material targetMaterial;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Start()
    {
        if (modelRenderer == null)
            modelRenderer = GetComponentInChildren<Renderer>();

        if (modelRenderer != null)
        {
            targetMaterial = modelRenderer.material;
            originalColor = targetMaterial.color;
        }

        Health health = GetComponent<Health>();
        if (health != null)
            health.OnHealthChanged.AddListener(OnTakeDamage);
    }

    void OnTakeDamage(float healthPercent)
    {
        Flash();
    }

    void Flash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        if (targetMaterial != null)
        {
            targetMaterial.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            targetMaterial.color = originalColor;
        }
    }
}
