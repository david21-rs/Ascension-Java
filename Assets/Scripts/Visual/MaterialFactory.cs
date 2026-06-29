// Creates tinted floor, wall, and character materials at runtime.
using UnityEngine;

public static class MaterialFactory
{
    private static Texture2D gridTexture;
    private static Texture2D noiseTexture;

    public static Material CreateFloorMaterial(Color tint)
    {
        Material mat = CreateLitMaterial(tint * 0.85f);
        mat.mainTexture = GetGridTexture();
        mat.mainTextureScale = new Vector2(8f, 8f);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.25f);
        return mat;
    }

    public static Material CreateWallMaterial(Color tint)
    {
        Material mat = CreateLitMaterial(tint);
        mat.mainTexture = GetNoiseTexture();
        mat.mainTextureScale = new Vector2(4f, 2f);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.1f);
        return mat;
    }

    public static Material CreateCeilingMaterial(Color tint)
    {
        Material mat = CreateLitMaterial(tint * 0.6f);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.05f);
        return mat;
    }

    public static Material CreateCharacterMaterial(Color color)
    {
        Material mat = CreateLitMaterial(color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.35f);
        return mat;
    }

    private static Material CreateLitMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit")
            ?? Shader.Find("Standard")
            ?? Shader.Find("Unlit/Color")
            ?? Shader.Find("Diffuse");

        Material mat = new Material(shader);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        mat.color = color;
        return mat;
    }

    private static Texture2D GetGridTexture()
    {
        if (gridTexture != null) return gridTexture;

        const int size = 64;
        gridTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        gridTexture.filterMode = FilterMode.Bilinear;
        gridTexture.wrapMode = TextureWrapMode.Repeat;

        Color baseC = new Color(0.32f, 0.35f, 0.42f);
        Color lineC = new Color(0.48f, 0.52f, 0.62f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool line = x % 8 == 0 || y % 8 == 0;
                gridTexture.SetPixel(x, y, line ? lineC : baseC);
            }
        }

        gridTexture.Apply();
        return gridTexture;
    }

    private static Texture2D GetNoiseTexture()
    {
        if (noiseTexture != null) return noiseTexture;

        const int size = 128;
        noiseTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        noiseTexture.filterMode = FilterMode.Bilinear;
        noiseTexture.wrapMode = TextureWrapMode.Repeat;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                float v = 0.5f + n * 0.28f;
                noiseTexture.SetPixel(x, y, new Color(v, v * 0.97f, v * 0.92f));
            }
        }

        noiseTexture.Apply();
        return noiseTexture;
    }
}
