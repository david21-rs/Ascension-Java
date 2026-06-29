// Pause overlay listing movement, combat, and UI key bindings.
using UnityEngine;
using UnityEngine.UI;

public static class HotkeysReference
{
    public const string Text =
        "MOVEMENT\n" +
        "  WASD - Move\n" +
        "  Shift - Sprint\n" +
        "  Space - Dash\n" +
        "  Mouse - Aim\n" +
        "  Scroll - Zoom in (default view is max zoom out)\n\n" +
        "COMBAT\n" +
        "  Left Click - Attack\n" +
        "  Right Click - Heavy attack (weapon-specific)\n" +
        "  E - Sidearm pistol (when not at an interact prompt)\n" +
        "  Y - Switch weapon (hub only)\n\n" +
        "HUB\n" +
        "  E - Talk / Enter gate / Forge / Crucible (when prompt visible)\n\n" +
        "UI\n" +
        "  Tab - Build overview (items + weapon)\n" +
        "  J - Journal (click entries for details)\n" +
        "  C - Codex (click entries, X to close)\n" +
        "  P / Esc - Pause menu\n\n" +
        "DIALOGUE\n" +
        "  E / Space / Click - Next line\n" +
        "  Q / Left Arrow - Previous line\n\n" +
        "QUIZ ROOMS\n" +
        "  E - Start quiz with Liskov\n" +
        "  Esc - Skip quiz\n\n" +
        "DEATH\n" +
        "  Returns you to the hub automatically";
}

public class HotkeysUI : MonoBehaviour
{
    public static HotkeysUI Instance { get; private set; }

    private GameObject panel;
    private bool isOpen;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        BuildIfMissing();
        Hide();
    }

    public void Toggle()
    {
        if (isOpen) Hide();
        else Show();
    }

    public void Show()
    {
        BuildIfMissing();
        if (panel != null) panel.SetActive(true);
        isOpen = true;
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        isOpen = false;
    }

    private void BuildIfMissing()
    {
        if (panel != null) return;

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("HotkeysCanvas", 95);

        panel = new GameObject("HotkeysPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.65f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.08f, 0.1f, 0.16f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(460f, 520f);

        Font font = UIStyle.GetFont();
        UIStyle.CreateCenteredLabel(box.transform, font, "CONTROLS", 32, new Color(0.6f, 0.85f, 1f), 220f);

        GameObject textObj = new GameObject("HotkeyText");
        textObj.transform.SetParent(box.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = font;
        txt.text = HotkeysReference.Text;
        txt.fontSize = 17;
        txt.alignment = TextAnchor.UpperLeft;
        txt.color = Color.white;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.08f, 0.1f);
        textRect.anchorMax = new Vector2(0.92f, 0.82f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        UIStyle.CreateButton(box.transform, font, "CLOSE", new Vector2(0.5f, 0.04f), Hide, new Color(0.25f, 0.3f, 0.4f));
    }
}
