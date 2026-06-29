// White semi-transparent swing trail attached to the weapon during attacks.
using UnityEngine;

public class WeaponAttackTrail : MonoBehaviour
{
    private TrailRenderer trail;
    private Transform tipAnchor;

    public static WeaponAttackTrail Ensure(Transform weaponMount)
    {
        if (weaponMount == null) return null;

        WeaponAttackTrail existing = weaponMount.GetComponent<WeaponAttackTrail>();
        if (existing != null) return existing;

        return weaponMount.gameObject.AddComponent<WeaponAttackTrail>();
    }

    void Awake()
    {
        tipAnchor = new GameObject("TrailTip").transform;
        tipAnchor.SetParent(transform, false);
        tipAnchor.localPosition = new Vector3(0f, 0.85f, 0.35f);

        trail = tipAnchor.gameObject.AddComponent<TrailRenderer>();
        trail.time = 0.22f;
        trail.minVertexDistance = 0.03f;
        trail.widthMultiplier = 0.14f;
        trail.numCapVertices = 4;
        trail.numCornerVertices = 4;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows = false;
        trail.emitting = false;
        trail.autodestruct = false;

        AnimationCurve width = new AnimationCurve();
        width.AddKey(0f, 1f);
        width.AddKey(1f, 0.15f);
        trail.widthCurve = width;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.55f, 0f),
                new GradientAlphaKey(0f, 1f)
            });
        trail.colorGradient = gradient;
        trail.material = CreateTrailMaterial();
    }

    public void Begin()
    {
        if (trail == null) return;
        trail.Clear();
        trail.emitting = true;
    }

    public void End()
    {
        if (trail == null) return;
        trail.emitting = false;
    }

    public void SetTipLocalOffset(Vector3 localOffset)
    {
        if (tipAnchor != null)
            tipAnchor.localPosition = localOffset;
    }

    private static Material CreateTrailMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
            ?? Shader.Find("Sprites/Default")
            ?? Shader.Find("Unlit/Color");

        Material mat = new Material(shader);
        mat.color = new Color(1f, 1f, 1f, 0.5f);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.5f));
        if (mat.HasProperty("_Surface"))
            mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend"))
            mat.SetFloat("_Blend", 0f);
        mat.renderQueue = 3000;
        return mat;
    }
}
