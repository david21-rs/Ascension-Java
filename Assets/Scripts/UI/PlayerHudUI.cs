// Player health bar with smooth fill and damage chunk animation.
using UnityEngine;
using UnityEngine.UI;

public class PlayerHudUI : MonoBehaviour
{
    private Health playerHealth;
    private Image fillImage;
    private Image damageChunkImage;
    private Text hpText;
    private float displayedFill = 1f;
    private float chunkFill = 1f;

    void Start()
    {
        playerHealth = GetComponent<Health>();
        BuildHud();

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(OnHealthChanged);
            OnHealthChanged(playerHealth.HealthPercent);
        }
    }

    void Update()
    {
        if (fillImage == null) return;

        displayedFill = Mathf.Lerp(displayedFill, playerHealth != null ? playerHealth.HealthPercent : 0f,
            Time.deltaTime * 8f);
        fillImage.fillAmount = displayedFill;

        chunkFill = Mathf.Lerp(chunkFill, displayedFill, Time.deltaTime * 2.5f);
        if (damageChunkImage != null)
            damageChunkImage.fillAmount = chunkFill;

        if (hpText != null && playerHealth != null)
            hpText.text = $"{Mathf.CeilToInt(playerHealth.CurrentHealth)} / {Mathf.CeilToInt(playerHealth.MaxHealth)}";
    }

    private void OnHealthChanged(float percent)
    {
        if (percent < displayedFill - 0.01f)
            ScreenShake.AddTrauma(0.15f);
    }

    public void SnapToCurrentHealth()
    {
        if (playerHealth == null) return;
        displayedFill = playerHealth.HealthPercent;
        chunkFill = displayedFill;
        if (fillImage != null)
            fillImage.fillAmount = displayedFill;
        if (damageChunkImage != null)
            damageChunkImage.fillAmount = chunkFill;
    }

    private void BuildHud()
    {
        Canvas canvas = UIStyle.CreateOverlayCanvas("PlayerHudCanvas", 10);
        Font font = UIStyle.GetFont();
        Sprite barSprite = UIStyle.GetWhiteSprite();

        GameObject panel = new GameObject("HealthPanel");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = new Vector2(32f, -32f);
        panelRect.sizeDelta = new Vector2(340f, 56f);

        Image panelBg = panel.AddComponent<Image>();
        panelBg.color = new Color(0.05f, 0.07f, 0.12f, 0.82f);

        GameObject border = CreateBarChild(panel.transform, "Border", Vector2.zero, Vector2.one,
            new Vector2(6f, 6f), new Color(0.35f, 0.55f, 0.85f, 0.9f), false);

        GameObject chunkObj = CreateBarChild(panel.transform, "DamageChunk", Vector2.zero, Vector2.one,
            new Vector2(10f, 10f), new Color(0.75f, 0.2f, 0.15f, 0.85f), true);
        damageChunkImage = chunkObj.GetComponent<Image>();
        damageChunkImage.sprite = barSprite;

        GameObject fillObj = CreateBarChild(panel.transform, "Fill", Vector2.zero, Vector2.one,
            new Vector2(10f, 10f), new Color(0.25f, 0.85f, 0.45f, 1f), true);
        fillImage = fillObj.GetComponent<Image>();
        fillImage.sprite = barSprite;

        GameObject labelObj = new GameObject("HpLabel");
        labelObj.transform.SetParent(panel.transform, false);
        hpText = labelObj.AddComponent<Text>();
        hpText.font = font;
        hpText.fontSize = 18;
        hpText.fontStyle = FontStyle.Bold;
        hpText.color = new Color(1f, 0.92f, 0.35f);
        hpText.alignment = TextAnchor.MiddleCenter;
        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(12f, 0f);
        labelRect.offsetMax = new Vector2(-12f, 0f);

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panel.transform, false);
        Text title = titleObj.AddComponent<Text>();
        title.font = font;
        title.text = "BYTE HEALTH";
        title.fontSize = 11;
        title.color = new Color(0.55f, 0.75f, 1f);
        title.alignment = TextAnchor.UpperLeft;
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 0f);
        titleRect.anchoredPosition = new Vector2(0f, 4f);
        titleRect.sizeDelta = new Vector2(0f, 16f);
    }

    private static GameObject CreateBarChild(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 padding, Color color, bool filled)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = color;
        if (filled)
        {
            img.sprite = UIStyle.GetWhiteSprite();
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = padding;
        rect.offsetMax = -padding;
        return obj;
    }
}
