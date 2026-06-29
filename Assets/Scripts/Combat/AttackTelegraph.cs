// Spawns temporary floor markers warning where an attack will land.
using System.Collections;
using UnityEngine;

public class AttackTelegraph : MonoBehaviour
{
    public static AttackTelegraph Show(Vector3 worldPosition, float radius, float duration, Color? color = null)
    {
        Color baseColor = color ?? new Color(1f, 0.08f, 0.08f, 0.55f);
        GameObject root = new GameObject("AttackTelegraph");
        AttackTelegraph telegraph = root.AddComponent<AttackTelegraph>();
        telegraph.StartTelegraph(worldPosition, radius, duration, baseColor);
        return telegraph;
    }

    public static AttackTelegraph ShowDirectional(Vector3 worldPosition, Vector3 direction, float radius, float angle, float duration)
    {
        AttackTelegraph telegraph = Show(worldPosition, radius, duration, new Color(1f, 0.1f, 0.05f, 0.6f));
        telegraph.ConfigureDirection(direction, angle);
        return telegraph;
    }

    private Material telegraphMaterial;
    private Material outerMaterial;
    private bool ownsMaterial;
    private Coroutine pulseRoutine;
    private Transform fillTransform;

    private void StartTelegraph(Vector3 worldPosition, float radius, float duration, Color color)
    {
        transform.position = new Vector3(worldPosition.x, 0.05f, worldPosition.z);

        fillTransform = CreateDisc("Fill", radius * 2f, 0.02f, color);
        CreateDisc("OuterRing", radius * 2.25f, 0.015f, new Color(color.r, color.g, color.b, color.a * 0.55f));
        CreateStripeRing(radius * 2.1f);

        Renderer rend = fillTransform.GetComponent<Renderer>();
        telegraphMaterial = CreateTelegraphMaterial(rend, color);
        pulseRoutine = StartCoroutine(PulseAndDestroy(duration, color));
    }

    private void ConfigureDirection(Vector3 direction, float angle)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        fillTransform.localScale = new Vector3(fillTransform.localScale.x, fillTransform.localScale.y, fillTransform.localScale.z * 0.55f);
    }

    private Transform CreateDisc(string name, float diameter, float height, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(transform, false);
        go.transform.localScale = new Vector3(diameter, height, diameter);
        Destroy(go.GetComponent<Collider>());
        Material mat = CreateTelegraphMaterial(go.GetComponent<Renderer>(), color);
        if (name == "OuterRing")
            outerMaterial = mat;
        return go.transform;
    }

    private void CreateStripeRing(float diameter)
    {
        int segments = 12;
        for (int i = 0; i < segments; i++)
        {
            if (i % 2 == 0) continue;
            float t = i / (float)segments;
            float ang = t * Mathf.PI * 2f;
            Vector3 offset = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * (diameter * 0.5f);

            GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stripe.name = $"Stripe_{i}";
            stripe.transform.SetParent(transform, false);
            stripe.transform.localPosition = offset;
            stripe.transform.localScale = new Vector3(0.35f, 0.03f, 0.9f);
            stripe.transform.localRotation = Quaternion.Euler(0f, -ang * Mathf.Rad2Deg, 0f);
            Destroy(stripe.GetComponent<Collider>());
            stripe.GetComponent<Renderer>().material = CreateTelegraphMaterial(stripe.GetComponent<Renderer>(),
                new Color(0.9f, 0.05f, 0.05f, 0.75f));
        }
    }

    private static Material CreateTelegraphMaterial(Renderer rend, Color color)
    {
        Shader shader = FindTelegraphShader();
        Material mat = shader != null ? new Material(shader) : rend.material;
        mat.color = color;
        if (shader != null && shader.name.Contains("Universal Render Pipeline/Lit"))
            mat.SetFloat("_Surface", 1f);
        rend.material = mat;
        return mat;
    }

    private static Shader FindTelegraphShader()
    {
        return Shader.Find("Universal Render Pipeline/Lit")
            ?? Shader.Find("Universal Render Pipeline/Unlit")
            ?? Shader.Find("Unlit/Color")
            ?? Shader.Find("Standard")
            ?? Shader.Find("Diffuse");
    }

    private IEnumerator PulseAndDestroy(float duration, Color baseColor)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * 14f);
            Color c = baseColor;
            c.a = Mathf.Lerp(0.3f, 0.75f, pulse);
            if (telegraphMaterial != null)
                telegraphMaterial.color = c;
            if (outerMaterial != null)
            {
                Color outer = c;
                outer.a *= 0.65f;
                outerMaterial.color = outer;
            }
            yield return null;
        }

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (ownsMaterial && telegraphMaterial != null)
            Destroy(telegraphMaterial);
    }
}
