// Screen-space boss nameplate and phase health bar.
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public static class BossHealthBar
{
    private static GameObject root;
    private static Text nameText;
    private static Text phaseText;
    private static Text hpText;
    private static Text subtitleText;
    private static Image fillImage;
    private static BossBase activeBoss;
    private static Font font;
    private static bool phaseAnimating;
    private static BossHealthBarUpdater updater;

    public static void Show(BossBase boss)
    {
        BuildIfMissing();
        EnsureUpdater();
        activeBoss = boss;
        root.SetActive(true);
        nameText.text = boss.BossName;
        Refresh(boss);
    }

    public static void Hide()
    {
        phaseAnimating = false;
        if (root != null) root.SetActive(false);
        activeBoss = null;
        if (subtitleText != null) subtitleText.text = "";
    }

    public static void Refresh(BossBase boss)
    {
        if (boss == null || fillImage == null) return;

        float percent = Mathf.Clamp01(boss.HealthPercent);
        if (!phaseAnimating)
            fillImage.fillAmount = percent;

        if (phaseText != null)
            phaseText.text = $"Phase {boss.CurrentPhase}";

        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(boss.CurrentHealth)} / {Mathf.CeilToInt(boss.MaxHealth)}";
    }

    internal static void TickUpdate()
    {
        if (activeBoss == null || root == null || !root.activeSelf)
            return;

        Refresh(activeBoss);
    }

    public static void ShowSubtitle(string line)
    {
        BuildIfMissing();
        if (subtitleText != null) subtitleText.text = line;
    }

    public static void PlayPhaseTransition(BossBase boss, string phaseName)
    {
        if (root == null || boss == null) return;
        MonoBehaviour host = boss;
        host.StartCoroutine(PhaseTransitionAnim(boss, phaseName));
    }

    private static IEnumerator PhaseTransitionAnim(BossBase boss, string phaseName)
    {
        phaseAnimating = true;
        float original = fillImage != null ? fillImage.fillAmount : boss.HealthPercent;

        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            if (fillImage != null)
                fillImage.fillAmount = Mathf.Lerp(original, 0f, t / 0.4f);
            yield return null;
        }

        if (phaseText != null)
            phaseText.text = $"Phase {boss.CurrentPhase}: {phaseName}";

        float target = Mathf.Clamp01(boss.HealthPercent);
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            if (fillImage != null)
                fillImage.fillAmount = Mathf.Lerp(0f, target, t / 0.4f);
            yield return null;
        }

        phaseAnimating = false;
        Refresh(boss);
    }

    private static void EnsureUpdater()
    {
        if (updater != null) return;

        GameObject stale = GameObject.Find("BossHealthBarUpdater");
        if (stale != null)
            Object.Destroy(stale);

        GameObject host = new GameObject("BossHealthBarUpdater");
        Object.DontDestroyOnLoad(host);
        updater = host.AddComponent<BossHealthBarUpdater>();
    }

    private static void BuildIfMissing()
    {
        if (root != null) return;

        font = UIStyle.GetFont();
        Sprite uiSprite = UIStyle.GetWhiteSprite();
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("BossHealthCanvas", 180);

        root = new GameObject("BossHealthBar");
        root.transform.SetParent(canvas.transform, false);
        RectTransform rt = root.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.2f, 0.92f);
        rt.anchorMax = new Vector2(0.8f, 0.99f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image bg = root.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.12f, 0.9f);

        nameText = CreateText(root.transform, "BossName", 22, FontStyle.Bold,
            new Vector2(0.02f, 0.55f), new Vector2(0.98f, 0.95f), TextAnchor.UpperCenter);
        phaseText = CreateText(root.transform, "Phase", 16, FontStyle.Italic,
            new Vector2(0.02f, 0.1f), new Vector2(0.98f, 0.5f), TextAnchor.LowerCenter);

        GameObject barBg = new GameObject("BarBg");
        barBg.transform.SetParent(root.transform, false);
        Image barBgImg = barBg.AddComponent<Image>();
        barBgImg.sprite = uiSprite;
        barBgImg.color = new Color(0.15f, 0.15f, 0.2f);
        RectTransform barBgRt = barBg.GetComponent<RectTransform>();
        barBgRt.anchorMin = new Vector2(0.05f, 0.35f);
        barBgRt.anchorMax = new Vector2(0.95f, 0.55f);
        barBgRt.offsetMin = Vector2.zero;
        barBgRt.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(barBg.transform, false);
        fillImage = fill.AddComponent<Image>();
        fillImage.sprite = uiSprite;
        fillImage.color = new Color(0.85f, 0.2f, 0.15f);
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        RectTransform fillRt = fill.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;

        hpText = CreateText(root.transform, "HpText", 14, FontStyle.Normal,
            new Vector2(0.05f, 0.35f), new Vector2(0.95f, 0.55f), TextAnchor.MiddleCenter);
        hpText.color = new Color(0.95f, 0.95f, 1f);

        GameObject subObj = new GameObject("Subtitle");
        subObj.transform.SetParent(canvas.transform, false);
        RectTransform subRt = subObj.AddComponent<RectTransform>();
        subRt.anchorMin = new Vector2(0.1f, 0.04f);
        subRt.anchorMax = new Vector2(0.9f, 0.1f);
        subRt.offsetMin = Vector2.zero;
        subRt.offsetMax = Vector2.zero;
        subtitleText = subObj.AddComponent<Text>();
        subtitleText.font = font;
        subtitleText.fontSize = 20;
        subtitleText.alignment = TextAnchor.MiddleCenter;
        subtitleText.color = Color.white;

        EnsureUpdater();
        root.SetActive(false);
    }

    private static Text CreateText(Transform parent, string name, int size, FontStyle style,
        Vector2 min, Vector2 max, TextAnchor align)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text t = obj.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = align;
        t.color = Color.white;
        RectTransform r = obj.GetComponent<RectTransform>();
        r.anchorMin = min;
        r.anchorMax = max;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        return t;
    }
}
