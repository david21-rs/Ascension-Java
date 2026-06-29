
// Developer room skip menu. Type "school" while paused to open.
using UnityEngine;
using UnityEngine.UI;

public class DevSkipMenu : MonoBehaviour
{
    public static DevSkipMenu Instance { get; private set; }
    public const string CheatCode = "school";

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
        BuildUI();
        Hide();
    }

    public void Show()
    {
        isOpen = true;
        if (panel != null) panel.SetActive(true);
    }

    public void Hide()
    {
        isOpen = false;
        if (panel != null) panel.SetActive(false);
    }

    public bool IsOpen => isOpen;

    private void BuildUI()
    {
        Canvas canvas = UIStyle.CreateOverlayCanvas("DevSkipCanvas", 95);
        Font font = UIStyle.GetFont();

        panel = new GameObject("DevSkipPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0.05f, 0.02f, 0.82f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.06f, 0.12f, 0.08f, 0.97f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(540f, 520f);

        UIStyle.CreateCenteredLabel(box.transform, font, "DEV SKIP", 32, new Color(0.55f, 1f, 0.7f), 220f);
        UIStyle.CreateCenteredLabel(box.transform, font, "Jump to a combat room for testing", 15, new Color(0.75f, 0.85f, 0.78f), 185f);

        float y = 0.72f;
        const float step = 0.078f;

        AddSkipButton(box.transform, font, "Act 1 Mix (OOM + ConcurrentMod)", ref y, step, 0, 4);
        AddSkipButton(box.transform, font, "Act 1 Boss: Garbage Collector", ref y, step, 0, 7);
        AddSkipButton(box.transform, font, "Act 2 Intro (ClassCast)", ref y, step, 1, 0);
        AddSkipButton(box.transform, font, "Act 2 Mix (IllegalState + DeadLock)", ref y, step, 1, 4);
        AddSkipButton(box.transform, font, "Act 2 Boss: JVM", ref y, step, 1, 7);
        AddSkipButton(box.transform, font, "Act 3 Intro (Race Condition)", ref y, step, 2, 0);
        AddSkipButton(box.transform, font, "Act 3 Mix (Unsupported + Security)", ref y, step, 2, 4);
        AddSkipButton(box.transform, font, "Act 3 Boss: Java", ref y, step, 2, 7);

        UIStyle.CreateButton(box.transform, font, "CLOSE", new Vector2(0.5f, 0.06f), Hide, new Color(0.35f, 0.45f, 0.38f));
    }

    private static void AddSkipButton(Transform parent, Font font, string label, ref float y, float step, int tier, int roomInTier)
    {
        int capturedTier = tier;
        int capturedRoom = roomInTier;
        UIStyle.CreateButton(parent, font, label, new Vector2(0.5f, y), () => SkipTo(capturedTier, capturedRoom), new Color(0.18f, 0.42f, 0.28f));
        y -= step;
    }

    private static void SkipTo(int tierIndex, int roomInTier)
    {
        ProceduralDungeonGenerator generator = Object.FindAnyObjectByType<ProceduralDungeonGenerator>();
        if (generator == null)
        {
            Debug.LogWarning("DevSkip: no ProceduralDungeonGenerator in scene.");
            return;
        }

        generator.DevSkipToRoom(tierIndex, roomInTier);
    }
}
