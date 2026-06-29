// Journal UI for choosing which discovered quiz to replay.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizPickerUI : MonoBehaviour
{
    public static QuizPickerUI Instance { get; private set; }

    private GameObject panel;
    private Transform buttonRoot;
    private Action<string> onPicked;
    private Font font;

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

    public void Show(IReadOnlyList<string> quizIds, Action<string> picked)
    {
        BuildIfMissing();
        onPicked = picked;
        panel.SetActive(true);
        GameplayStateManager.Instance?.SetDialogueLogOpen(true);

        for (int i = buttonRoot.childCount - 1; i >= 0; i--)
            Destroy(buttonRoot.GetChild(i).gameObject);

        GameDatabase db = GameContentFactory.CreateDefaultDatabase();
        foreach (string quizId in quizIds)
        {
            QuizData quiz = db.GetQuiz(quizId);
            string label = quiz != null ? quiz.question : quizId;
            if (label.Length > 72) label = label.Substring(0, 69) + "...";
            string captured = quizId;
            CreatePickerRow(label, () => Pick(captured));
        }

        CreatePickerRow("Cancel", Hide);
    }

    private void CreatePickerRow(string label, Action onClick)
    {
        GameObject row = new GameObject("PickerRow");
        row.transform.SetParent(buttonRoot, false);
        Image bg = row.AddComponent<Image>();
        bg.color = new Color(0.16f, 0.22f, 0.34f, 0.95f);
        Button btn = row.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.onClick.AddListener(() => onClick());
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 44f;
        le.preferredHeight = 44f;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(row.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = 17;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = Color.white;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 4f);
        textRect.offsetMax = new Vector2(-12f, -4f);
    }

    private void Pick(string quizId)
    {
        Action<string> callback = onPicked;
        Hide();
        callback?.Invoke(quizId);
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        onPicked = null;
        GameplayStateManager.Instance?.SetDialogueLogOpen(false);
    }

    private void BuildIfMissing()
    {
        if (panel != null) return;

        font = UIStyle.GetFont();
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("QuizPickerCanvas", 240);

        panel = new GameObject("QuizPickerPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.65f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.08f, 0.09f, 0.14f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(640f, 420f);

        UIStyle.CreateCenteredLabel(box.transform, font, "CHOOSE A PRACTICE QUIZ", 26, new Color(0.85f, 0.65f, 1f), 170f);

        GameObject scrollObj = new GameObject("Scroll");
        scrollObj.transform.SetParent(box.transform, false);
        RectTransform scrollRect = scrollObj.AddComponent<RectTransform>();
        scrollRect.anchorMin = new Vector2(0.06f, 0.12f);
        scrollRect.anchorMax = new Vector2(0.94f, 0.78f);
        scrollRect.offsetMin = Vector2.zero;
        scrollRect.offsetMax = Vector2.zero;

        ScrollRect scroll = scrollObj.AddComponent<ScrollRect>();
        scroll.horizontal = false;

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        viewport.AddComponent<Image>().color = new Color(0.05f, 0.06f, 0.1f, 0.4f);
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        UIStyle.Stretch(viewport);

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = viewportRect;
        scroll.content = content.GetComponent<RectTransform>();
        buttonRoot = content.transform;
    }
}
