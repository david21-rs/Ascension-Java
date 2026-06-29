// Full-screen death overlay with return-to-hub prompt.
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    private GameObject panel;
    private Text messageText;

    public void BuildIfMissing()
    {
        if (panel != null) return;

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        panel = new GameObject("GameOverPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.85f);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panel.transform, false);
        Text title = titleObj.AddComponent<Text>();
        title.font = font;
        title.text = "Process finished with exit code 1";
        title.fontSize = 42;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = new Color(1f, 0.35f, 0.35f);
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.1f, 0.55f);
        titleRect.anchorMax = new Vector2(0.9f, 0.75f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        GameObject msgObj = new GameObject("Message");
        msgObj.transform.SetParent(panel.transform, false);
        messageText = msgObj.AddComponent<Text>();
        messageText.font = font;
        messageText.text = "Press R to restart the run.";
        messageText.fontSize = 26;
        messageText.alignment = TextAnchor.MiddleCenter;
        RectTransform msgRect = msgObj.GetComponent<RectTransform>();
        msgRect.anchorMin = new Vector2(0.1f, 0.35f);
        msgRect.anchorMax = new Vector2(0.9f, 0.5f);
        msgRect.offsetMin = Vector2.zero;
        msgRect.offsetMax = Vector2.zero;

        panel.SetActive(false);
    }

    public void Show(bool won = false)
    {
        BuildIfMissing();
        if (panel == null) return;

        messageText.text = won
            ? "Runtime stabilized. Press R to return."
            : "Press R to restart the run.";

        panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }
}
