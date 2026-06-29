// Applies fog, lighting, and hides legacy scene geometry once.
using UnityEngine;

public static class EnvironmentController
{
    private static bool applied;

    public static void Apply()
    {
        if (applied) return;
        applied = true;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.12f, 0.14f, 0.22f);
        RenderSettings.fogDensity = 0.0022f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.38f, 0.4f, 0.48f);

        Light sun = Object.FindAnyObjectByType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = new Color(0.95f, 0.92f, 0.85f);
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        HideLegacyPlane();
    }

    private static void HideLegacyPlane()
    {
        GameObject plane = GameObject.Find("Plane");
        if (plane != null)
            plane.SetActive(false);

        GameObject voidFloor = GameObject.Find("VoidFloor");
        if (voidFloor != null)
            voidFloor.SetActive(false);
    }
}
