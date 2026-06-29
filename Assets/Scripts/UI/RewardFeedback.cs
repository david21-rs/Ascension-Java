// Screen flash and floating text when the player earns a quiz reward.
using UnityEngine;
using UnityEngine.UI;

public static class RewardFeedback
{
    public static void Show(Vector3 worldPosition, string primary, string secondary, Color color)
    {
        CombatTextManager.Show(worldPosition + Vector3.up * 0.5f, primary, color, CombatTextType.Heal);
        CombatTextManager.Show(worldPosition, secondary, color, CombatTextType.Heal);
        ScreenShake.AddTrauma(0.12f);

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("RewardFlashCanvas", 240);
        GameObject flash = new GameObject("RewardFlash");
        flash.transform.SetParent(canvas.transform, false);
        Image img = flash.AddComponent<Image>();
        img.color = new Color(color.r, color.g, color.b, 0.25f);
        RectTransform rect = flash.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        flash.AddComponent<RewardFlashFade>();
    }
}

public class RewardFlashFade : MonoBehaviour
{
    private Image image;
    private float timer;
    private const float Duration = 0.6f;

    void Awake() => image = GetComponent<Image>();

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (image != null)
        {
            Color c = image.color;
            c.a = Mathf.Lerp(0.25f, 0f, timer / Duration);
            image.color = c;
        }

        if (timer >= Duration)
            Destroy(gameObject);
    }
}
