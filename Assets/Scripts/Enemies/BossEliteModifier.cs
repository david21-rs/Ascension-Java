// Scales up a regular enemy into a tougher mini-boss variant.
using UnityEngine;

public class BossEliteModifier : MonoBehaviour
{
    [SerializeField] private float healthMultiplier = 3.5f;
    [SerializeField] private float scaleMultiplier = 1.75f;
    [SerializeField] private Color auraColor = new Color(1f, 0.35f, 0.2f, 0.85f);

    public void Apply()
    {
        transform.localScale *= scaleMultiplier;
        bool scaled = TryScaleHealthFields();

        if (!scaled)
            Debug.LogWarning($"BossEliteModifier: no scalable health fields found on {name}.");

        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            Material mat = renderer.material;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", auraColor * 0.35f);
            }
        }

        GameObject aura = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        aura.name = "BossAura";
        aura.transform.SetParent(transform, false);
        aura.transform.localPosition = Vector3.up * 0.5f;
        aura.transform.localScale = Vector3.one * 1.6f;
        Object.Destroy(aura.GetComponent<Collider>());
        aura.GetComponent<Renderer>().material.color = new Color(auraColor.r, auraColor.g, auraColor.b, 0.12f);
    }

    private bool TryScaleHealthFields()
    {
        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
        {
            if (behaviour == null || behaviour == this) continue;

            if (TryScaleField(behaviour, "maxHealth", "currentHealth")
                || TryScaleField(behaviour, "baseHealth", "currentBaseHealth")
                || TryScaleField(behaviour, "segmentHealth", null))
            {
                RefreshHealthBar(behaviour);
                return true;
            }
        }

        return false;
    }

    private bool TryScaleField(MonoBehaviour behaviour, string maxFieldName, string currentFieldName)
    {
        System.Reflection.FieldInfo healthField = behaviour.GetType().GetField(maxFieldName,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
        if (healthField == null || healthField.FieldType != typeof(float))
            return false;

        float max = (float)healthField.GetValue(behaviour);
        max *= healthMultiplier;
        healthField.SetValue(behaviour, max);

        if (!string.IsNullOrEmpty(currentFieldName))
        {
            System.Reflection.FieldInfo currentField = behaviour.GetType().GetField(currentFieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (currentField != null && currentField.FieldType == typeof(float))
                currentField.SetValue(behaviour, max);
        }

        return true;
    }

    private static void RefreshHealthBar(MonoBehaviour behaviour)
    {
        if (behaviour is BossBase boss)
        {
            boss.ResyncHealthBar();
            return;
        }

        if (behaviour is IHealthReadable)
            EnemyHealthBar.Attach(behaviour.transform, (IHealthReadable)behaviour);
    }
}
