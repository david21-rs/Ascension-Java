using UnityEngine;

public static class EnemyVisualBuilder
{
    public static void Apply(GameObject root, string id, Color accentColor)
    {
        Transform model = new GameObject("EnemyModel").transform;
        model.SetParent(root.transform, false);

        Material bodyMat = MaterialFactory.CreateCharacterMaterial(accentColor);
        Material accentMat = MaterialFactory.CreateCharacterMaterial(Lighten(accentColor, 0.25f));
        Material darkMat = MaterialFactory.CreateCharacterMaterial(Darken(accentColor, 0.2f));

        switch (id)
        {
            case "nullpointer":
                CreatePart(model, "Body", PrimitiveType.Sphere, new Vector3(0f, 1f, 0f),
                    new Vector3(0.9f, 0.9f, 0.9f), bodyMat);
                break;

            case "stackoverflow":
                // Stack frames are spawned at runtime; no base mesh.
                Object.Destroy(model.gameObject);
                break;

            case "outofmemory":
                CreatePart(model, "Body", PrimitiveType.Sphere, new Vector3(0f, 1f, 0f),
                    new Vector3(1.1f, 1.1f, 1.1f), bodyMat);
                break;

            case "concurrentmod":
                CreatePart(model, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.5f, 0.5f),
                    new Vector3(0.6f, 1.2f, 0.6f), bodyMat);
                CreatePart(model, "Head", PrimitiveType.Cube, new Vector3(0f, 3f, 0.5f),
                    new Vector3(0.7f, 0.7f, 0.7f), accentMat, new Vector3(45f, 45f, 0f));
                break;

            case "classcast":
                CreatePart(model, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.5f, 0f),
                    new Vector3(0.55f, 1.1f, 0.55f), bodyMat);
                CreatePart(model, "Mask", PrimitiveType.Cube, new Vector3(0f, 2.35f, 0.35f),
                    new Vector3(0.55f, 0.35f, 0.2f), accentMat);
                break;

            case "arrayindex":
                // Segments are built at runtime.
                Object.Destroy(model.gameObject);
                break;

            case "illegalstate":
                CreatePart(model, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.5f, 0f),
                    new Vector3(0.5f, 1f, 0.5f), bodyMat);
                break;

            case "deadlock":
                CreatePart(model, "Body", PrimitiveType.Cylinder, new Vector3(0f, 1.2f, 0f),
                    new Vector3(0.55f, 1.1f, 0.55f), bodyMat);
                CreatePart(model, "Core", PrimitiveType.Sphere, new Vector3(0f, 1.2f, 0f),
                    new Vector3(0.35f, 0.35f, 0.35f), accentMat);
                break;

            case "racecondition":
                CreatePart(model, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.4f, 0f),
                    new Vector3(0.45f, 0.95f, 0.45f), bodyMat);
                break;

            case "bufferoverflow":
                CreatePart(model, "Core", PrimitiveType.Cube, new Vector3(0f, 1f, 0f),
                    new Vector3(0.7f, 0.7f, 0.7f), bodyMat);
                break;

            case "unsupportedoperation":
                CreatePart(model, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.5f, 0f),
                    new Vector3(0.5f, 1f, 0.5f), bodyMat);
                break;

            case "securityexception":
                CreatePart(model, "Body", PrimitiveType.Cube, new Vector3(0f, 1.1f, 0f),
                    new Vector3(0.75f, 1.1f, 0.75f), darkMat);
                CreatePart(model, "Crest", PrimitiveType.Cube, new Vector3(0f, 1.95f, 0f),
                    new Vector3(0.35f, 0.2f, 0.35f), accentMat);
                break;

            default:
                CreatePart(model, "Body", PrimitiveType.Capsule, new Vector3(0f, 1.5f, 0f),
                    new Vector3(0.5f, 1f, 0.5f), bodyMat);
                break;
        }
    }

    private static void CreatePart(Transform parent, string name, PrimitiveType type, Vector3 localPos,
        Vector3 scale, Material material, Vector3? eulerAngles = null)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;
        if (eulerAngles.HasValue)
            part.transform.localEulerAngles = eulerAngles.Value;
        Object.Destroy(part.GetComponent<Collider>());
        part.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static Color Lighten(Color color, float amount)
    {
        return new Color(
            Mathf.Clamp01(color.r + amount),
            Mathf.Clamp01(color.g + amount),
            Mathf.Clamp01(color.b + amount),
            color.a);
    }

    private static Color Darken(Color color, float amount)
    {
        return new Color(
            Mathf.Clamp01(color.r - amount),
            Mathf.Clamp01(color.g - amount),
            Mathf.Clamp01(color.b - amount),
            color.a);
    }
}
