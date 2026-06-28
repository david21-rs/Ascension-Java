using System.Collections.Generic;
using UnityEngine;

// Marks geometry that should fade when blocking the camera's view of the player,
// or when the player is physically nearby (proximity fade).
[DisallowMultipleComponent]
public class OcclusionFadeTarget : MonoBehaviour
{
    // Static registry so CameraWallOcclusion can iterate all active targets
    // cheaply without FindObjectsByType every frame.
    private static readonly HashSet<OcclusionFadeTarget> all = new HashSet<OcclusionFadeTarget>();
    public static IEnumerable<OcclusionFadeTarget> All => all;

    [SerializeField] private float fadedAlpha = 0.22f;

    private Renderer[] renderers;
    private Material[][] originalMaterials;
    private Material[][] fadedMaterials;
    private float currentOpacity = 1f;

    void Awake()
    {
        all.Add(this);
        renderers = GetComponentsInChildren<Renderer>(true);
        originalMaterials = new Material[renderers.Length][];
        fadedMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] shared = renderers[i].materials;
            originalMaterials[i] = new Material[shared.Length];
            fadedMaterials[i] = new Material[shared.Length];

            for (int m = 0; m < shared.Length; m++)
            {
                originalMaterials[i][m] = shared[m];
                fadedMaterials[i][m] = CreateFadeInstance(shared[m], fadedAlpha);
            }
        }
    }

    void OnDestroy()
    {
        all.Remove(this);
        if (fadedMaterials == null) return;
        foreach (Material[] group in fadedMaterials)
        {
            if (group == null) continue;
            foreach (Material mat in group)
            {
                if (mat != null)
                    Destroy(mat);
            }
        }
    }

    public void SetOpacity(float opacity)
    {
        if (renderers == null || renderers.Length == 0) return;

        opacity = Mathf.Clamp01(opacity);
        if (Mathf.Approximately(opacity, currentOpacity))
            return;

        currentOpacity = opacity;

        if (opacity >= 0.98f)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].materials = originalMaterials[i];
            }
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            Material[] applied = new Material[fadedMaterials[i].Length];
            for (int m = 0; m < fadedMaterials[i].Length; m++)
            {
                applied[m] = fadedMaterials[i][m];
                SetMaterialAlpha(applied[m], opacity);
            }
            renderers[i].materials = applied;
        }
    }

    private static Material CreateFadeInstance(Material source, float alpha)
    {
        Material mat = new Material(source);
        ConfigureTransparent(mat);
        SetMaterialAlpha(mat, alpha);
        return mat;
    }

    private static void ConfigureTransparent(Material mat)
    {
        if (mat == null) return;

        if (mat.HasProperty("_Surface"))
            mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend"))
            mat.SetFloat("_Blend", 0f);
        if (mat.HasProperty("_ZWrite"))
            mat.SetFloat("_ZWrite", 0f);

        mat.SetOverrideTag("RenderType", "Transparent");
        mat.renderQueue = 3000;
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
    }

    private static void SetMaterialAlpha(Material mat, float alpha)
    {
        if (mat == null) return;

        if (mat.HasProperty("_BaseColor"))
        {
            Color c = mat.GetColor("_BaseColor");
            c.a = alpha;
            mat.SetColor("_BaseColor", c);
        }

        Color color = mat.color;
        color.a = alpha;
        mat.color = color;
    }
}
