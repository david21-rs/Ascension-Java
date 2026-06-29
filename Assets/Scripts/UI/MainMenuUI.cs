// Title screen with easy mode toggle and new run confirmation.
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MainMenuUI : MonoBehaviour
{
    public static MainMenuUI Instance { get; private set; }

    private GameObject panel;
    private GameObject confirmPanel;
    private GameObject finalConfirmPanel;
    private Toggle easyModeToggle;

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
        if (panel != null) panel.SetActive(true);
        if (easyModeToggle != null) easyModeToggle.isOn = GameSettings.EasyMode;
    }

    public void Hide()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (finalConfirmPanel != null) finalConfirmPanel.SetActive(false);
        if (panel != null) panel.SetActive(false);
    }

    private void BuildUI()
    {
        UIStyle.EnsureEventSystem();
        Canvas canvas = UIStyle.CreateOverlayCanvas("MainMenuCanvas");

        panel = new GameObject("MainMenuPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.02f, 0.03f, 0.08f, 0.94f);
        Stretch(panel);

        Font font = UIStyle.GetFont();

        CreateLabel(panel.transform, font, "SYNTAX REALM", 64, new Color(0.55f, 0.85f, 1f),
            new Vector2(0.5f, 0.72f), new Vector2(700f, 90f));

        CreateLabel(panel.transform, font, "An educational roguelike inside a crashed JVM", 22,
            new Color(0.7f, 0.75f, 0.85f), new Vector2(0.5f, 0.62f), new Vector2(900f, 40f));

        CreateButton(panel.transform, font, "BEGIN RUN", new Vector2(0.5f, 0.46f), OnPlayClicked,
            new Color(0.2f, 0.55f, 0.95f));

        easyModeToggle = CreateToggle(panel.transform, font, "Easy Mode (less damage taken, more damage dealt)",
            new Vector2(0.5f, 0.34f));

        CreateButton(panel.transform, font, "RESET PROGRESS", new Vector2(0.5f, 0.26f), ShowResetConfirm,
            new Color(0.55f, 0.22f, 0.22f));

        CreateButton(panel.transform, font, "QUIT", new Vector2(0.5f, 0.16f), OnQuitClicked,
            new Color(0.35f, 0.35f, 0.42f));

        BuildResetConfirmPanel(canvas.transform, font);
    }

    private void BuildResetConfirmPanel(Transform canvas, Font font)
    {
        confirmPanel = new GameObject("ResetConfirmPanel");
        confirmPanel.transform.SetParent(canvas, false);
        Image dim = confirmPanel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.75f);
        Stretch(confirmPanel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(confirmPanel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.1f, 0.08f, 0.12f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(520f, 280f);

        CreateLabel(box.transform, font,
            "Reset all progress?",
            30, new Color(1f, 0.75f, 0.55f), new Vector2(0.5f, 0.78f), new Vector2(460f, 50f));
        CreateLabel(box.transform, font,
            "This permanently deletes fragments, upgrades, journal entries, and quiz progress.",
            18, new Color(0.82f, 0.84f, 0.9f), new Vector2(0.5f, 0.58f), new Vector2(460f, 70f));

        CreateButton(box.transform, font, "CONTINUE", new Vector2(0.5f, 0.3f), ShowFinalResetConfirm,
            new Color(0.55f, 0.22f, 0.22f));
        CreateButton(box.transform, font, "CANCEL", new Vector2(0.5f, 0.12f), () =>
        {
            AudioManager.Instance?.PlayUiClick();
            confirmPanel.SetActive(false);
        }, new Color(0.3f, 0.35f, 0.45f));

        confirmPanel.SetActive(false);

        finalConfirmPanel = new GameObject("FinalResetConfirmPanel");
        finalConfirmPanel.transform.SetParent(canvas, false);
        Image finalDim = finalConfirmPanel.AddComponent<Image>();
        finalDim.color = new Color(0f, 0f, 0f, 0.82f);
        Stretch(finalConfirmPanel);

        GameObject finalBox = new GameObject("FinalBox");
        finalBox.transform.SetParent(finalConfirmPanel.transform, false);
        Image finalBoxBg = finalBox.AddComponent<Image>();
        finalBoxBg.color = new Color(0.14f, 0.06f, 0.08f, 0.98f);
        RectTransform finalBoxRect = finalBox.GetComponent<RectTransform>();
        finalBoxRect.anchorMin = finalBoxRect.anchorMax = new Vector2(0.5f, 0.5f);
        finalBoxRect.sizeDelta = new Vector2(520f, 240f);

        CreateLabel(finalBox.transform, font,
            "Final confirmation",
            28, new Color(1f, 0.45f, 0.4f), new Vector2(0.5f, 0.76f), new Vector2(460f, 44f));
        CreateLabel(finalBox.transform, font,
            "All fragments, upgrades, and journal progress will be permanently deleted.",
            17, new Color(0.9f, 0.82f, 0.82f), new Vector2(0.5f, 0.54f), new Vector2(460f, 60f));

        CreateButton(finalBox.transform, font, "YES, DELETE EVERYTHING", new Vector2(0.5f, 0.26f), ConfirmReset,
            new Color(0.75f, 0.12f, 0.12f));
        CreateButton(finalBox.transform, font, "GO BACK", new Vector2(0.5f, 0.1f), () =>
        {
            AudioManager.Instance?.PlayUiClick();
            finalConfirmPanel.SetActive(false);
            confirmPanel.SetActive(true);
        }, new Color(0.3f, 0.35f, 0.45f));

        finalConfirmPanel.SetActive(false);
    }

    private void ShowFinalResetConfirm()
    {
        AudioManager.Instance?.PlayUiClick();
        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (finalConfirmPanel != null) finalConfirmPanel.SetActive(true);
    }

    private void ShowResetConfirm()
    {
        AudioManager.Instance?.PlayUiClick();
        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    private void ConfirmReset()
    {
        AudioManager.Instance?.PlayUiClick();
        MetaProgressSave.ResetAllProgress();
        CodexManager.Instance?.ReloadFromSave();
        GameFlowManager.Instance?.ReturnToMainMenu();
        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (finalConfirmPanel != null) finalConfirmPanel.SetActive(false);
        Show();
    }

    private void OnPlayClicked()
    {
        AudioManager.Instance?.PlayUiClick();
        GameSettings.EasyMode = easyModeToggle != null && easyModeToggle.isOn;

        if (GameFlowManager.Instance == null)
        {
            Debug.LogError("GameFlowManager missing. Ensure SyntaxRealmBootstrap is active.");
            return;
        }

        GameFlowManager.Instance.StartRun();
    }

    private void OnQuitClicked()
    {
        AudioManager.Instance?.PlayUiClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void Stretch(GameObject obj)
    {
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Text CreateLabel(Transform parent, Font font, string text, int size, Color color,
        Vector2 anchor, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);
        Text label = obj.AddComponent<Text>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.fontStyle = FontStyle.Bold;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = sizeDelta;
        rect.anchoredPosition = Vector2.zero;
        return label;
    }

    private static Button CreateButton(Transform parent, Font font, string label, Vector2 anchor,
        UnityEngine.Events.UnityAction onClick, Color color)
    {
        GameObject obj = new GameObject(label + "Button");
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = color;
        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = new Vector2(320f, 56f);
        rect.anchoredPosition = Vector2.zero;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = 26;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontStyle = FontStyle.Bold;
        Stretch(textObj);
        return btn;
    }

    private static Toggle CreateToggle(Transform parent, Font font, string label, Vector2 anchor)
    {
        GameObject row = new GameObject("EasyModeToggle");
        row.transform.SetParent(parent, false);
        RectTransform rowRect = row.AddComponent<RectTransform>();
        rowRect.anchorMin = rowRect.anchorMax = anchor;
        rowRect.sizeDelta = new Vector2(520f, 36f);
        rowRect.anchoredPosition = Vector2.zero;

        GameObject toggleObj = new GameObject("Toggle");
        toggleObj.transform.SetParent(row.transform, false);
        Toggle toggle = toggleObj.AddComponent<Toggle>();
        Image bg = toggleObj.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.17f, 0.22f);
        RectTransform tRect = toggleObj.GetComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0f, 0.5f);
        tRect.anchorMax = new Vector2(0f, 0.5f);
        tRect.pivot = new Vector2(0f, 0.5f);
        tRect.sizeDelta = new Vector2(28f, 28f);
        tRect.anchoredPosition = new Vector2(0f, 0f);

        GameObject check = new GameObject("Check");
        check.transform.SetParent(toggleObj.transform, false);
        Image checkImg = check.AddComponent<Image>();
        checkImg.color = new Color(0.4f, 0.9f, 0.5f);
        Stretch(check);
        toggle.graphic = checkImg;
        toggle.isOn = GameSettings.EasyMode;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(row.transform, false);
        Text txt = labelObj.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = 20;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = new Color(0.85f, 0.88f, 0.95f);
        RectTransform lRect = labelObj.GetComponent<RectTransform>();
        lRect.anchorMin = new Vector2(0f, 0f);
        lRect.anchorMax = new Vector2(1f, 1f);
        lRect.offsetMin = new Vector2(40f, 0f);
        lRect.offsetMax = Vector2.zero;

        return toggle;
    }
}
