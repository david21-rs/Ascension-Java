// On-screen dialogue box with typewriter text and continue prompts.
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text speakerText;
    [SerializeField] private Text lineText;
    [SerializeField] private Text continueHint;
    [SerializeField] private float typeSpeed = 0.025f;

    private bool isTyping;
    private string fullLine;
    private float typeTimer;
    private int charIndex;

    public bool IsVisible => panel != null && panel.activeSelf;

    public void BuildIfMissing()
    {
        if (panel != null) return;

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("DialogueCanvas", 200);

        panel = new GameObject("DialoguePanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.08f, 0.92f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.1f, 0.05f);
        panelRect.anchorMax = new Vector2(0.9f, 0.28f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject speakerObj = new GameObject("Speaker");
        speakerObj.transform.SetParent(panel.transform, false);
        speakerText = speakerObj.AddComponent<Text>();
        speakerText.font = font;
        speakerText.fontSize = 28;
        speakerText.fontStyle = FontStyle.Bold;
        speakerText.alignment = TextAnchor.UpperLeft;
        RectTransform speakerRect = speakerObj.GetComponent<RectTransform>();
        speakerRect.anchorMin = new Vector2(0.03f, 0.65f);
        speakerRect.anchorMax = new Vector2(0.97f, 0.95f);
        speakerRect.offsetMin = Vector2.zero;
        speakerRect.offsetMax = Vector2.zero;

        GameObject lineObj = new GameObject("Line");
        lineObj.transform.SetParent(panel.transform, false);
        lineText = lineObj.AddComponent<Text>();
        lineText.font = font;
        lineText.fontSize = 24;
        lineText.alignment = TextAnchor.UpperLeft;
        lineText.horizontalOverflow = HorizontalWrapMode.Wrap;
        lineText.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform lineRect = lineObj.GetComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0.03f, 0.1f);
        lineRect.anchorMax = new Vector2(0.97f, 0.65f);
        lineRect.offsetMin = Vector2.zero;
        lineRect.offsetMax = Vector2.zero;

        GameObject hintObj = new GameObject("ContinueHint");
        hintObj.transform.SetParent(panel.transform, false);
        continueHint = hintObj.AddComponent<Text>();
        continueHint.font = font;
        continueHint.fontSize = 18;
        continueHint.text = "E / Click: next  |  Q / Left: back";
        continueHint.alignment = TextAnchor.LowerRight;
        continueHint.color = new Color(0.7f, 0.7f, 0.7f);
        RectTransform hintRect = hintObj.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.6f, 0.02f);
        hintRect.anchorMax = new Vector2(0.97f, 0.12f);
        hintRect.offsetMin = Vector2.zero;
        hintRect.offsetMax = Vector2.zero;

        panel.SetActive(false);
    }

    public void ShowLine(DialogueLine line)
    {
        if (panel == null) BuildIfMissing();
        panel.SetActive(true);
        speakerText.text = line.speakerName;
        speakerText.color = line.speakerColor;
        fullLine = line.lineText;
        charIndex = 0;
        lineText.text = string.Empty;
        isTyping = true;
        typeTimer = 0f;
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        isTyping = false;
    }

    void Update()
    {
        if (!IsVisible) return;

        if (isTyping)
        {
            typeTimer += Time.unscaledDeltaTime;
            while (typeTimer >= typeSpeed && charIndex < fullLine.Length)
            {
                typeTimer -= typeSpeed;
                charIndex++;
                lineText.text = fullLine.Substring(0, charIndex);
            }

            if (charIndex >= fullLine.Length)
                isTyping = false;
        }
    }

    public bool AdvanceRequested()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        if (Keyboard.current == null)
            return false;

        return Keyboard.current.eKey.wasPressedThisFrame
            || Keyboard.current.spaceKey.wasPressedThisFrame;
    }

    public bool TryAdvanceLine()
    {
        if (!AdvanceRequested()) return false;

        if (isTyping)
        {
            lineText.text = fullLine;
            isTyping = false;
            return false;
        }

        return true;
    }

    public bool BackRequested()
    {
        if (Keyboard.current == null)
            return false;

        return Keyboard.current.qKey.wasPressedThisFrame
            || Keyboard.current.leftArrowKey.wasPressedThisFrame;
    }
}
