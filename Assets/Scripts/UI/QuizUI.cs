// Multiple-choice quiz panel with shuffled answers and feedback text.
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class QuizUI : MonoBehaviour
{
    private GameObject panel;
    private Text speakerText;
    private Text questionText;
    private Text feedbackText;
    private Button[] optionButtons;
    private Text[] optionLabels;
    private Font font;
    private Button skipButton;

    private QuizData currentQuiz;
    private int[] shuffledIndices;
    private Action<bool> onComplete;
    private bool showRewardText = true;

    public bool IsVisible => panel != null && panel.activeSelf;

    public void BuildIfMissing()
    {
        if (panel != null) return;

        font = UIStyle.GetFont();
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("QuizCanvas", 250);

        panel = new GameObject("QuizPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.05f, 0.1f, 0.95f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.15f, 0.18f);
        panelRect.anchorMax = new Vector2(0.85f, 0.82f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        speakerText = CreateLabel("Speaker", panel.transform, 26, FontStyle.Bold,
            new Vector2(0.04f, 0.88f), new Vector2(0.96f, 0.97f), TextAnchor.UpperLeft);
        questionText = CreateLabel("Question", panel.transform, 22, FontStyle.Normal,
            new Vector2(0.04f, 0.68f), new Vector2(0.96f, 0.87f), TextAnchor.UpperLeft);
        questionText.horizontalOverflow = HorizontalWrapMode.Wrap;

        optionButtons = new Button[4];
        optionLabels = new Text[4];
        for (int i = 0; i < 4; i++)
        {
            float yMin = 0.48f - i * 0.12f;
            float yMax = yMin + 0.1f;
            GameObject btnObj = new GameObject($"Option_{i}");
            btnObj.transform.SetParent(panel.transform, false);
            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(0.12f, 0.16f, 0.24f, 0.95f);
            Button btn = btnObj.AddComponent<Button>();
            int captured = i;
            btn.onClick.AddListener(() => OnOptionClicked(captured));
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.06f, yMin);
            btnRect.anchorMax = new Vector2(0.94f, yMax);
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;

            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(btnObj.transform, false);
            Text label = labelObj.AddComponent<Text>();
            label.font = font;
            label.fontSize = 20;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(14f, 4f);
            labelRect.offsetMax = new Vector2(-14f, -4f);

            optionButtons[i] = btn;
            optionLabels[i] = label;
        }

        feedbackText = CreateLabel("Feedback", panel.transform, 20, FontStyle.Italic,
            new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.14f), TextAnchor.LowerLeft);
        feedbackText.color = new Color(0.75f, 0.85f, 1f);

        skipButton = CreateActionButton("SkipButton", panel.transform, "Skip (Esc)",
            new Vector2(0.72f, 0.88f), new Vector2(0.96f, 0.97f), () => RequestSkip());

        panel.SetActive(false);
    }

    void Update()
    {
        if (!IsVisible || onComplete == null) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            RequestSkip();
    }

    public void RequestSkip()
    {
        if (currentQuiz == null || onComplete == null) return;

        foreach (Button btn in optionButtons)
            btn.interactable = false;

        feedbackText.text = "Skipped. No reward.";

        Action<bool> callback = onComplete;
        onComplete = null;
        callback?.Invoke(false);
    }

    public void ShowQuiz(QuizData quiz, Action<bool> completeCallback, bool showRewards = true)
    {
        BuildIfMissing();
        if (quiz == null || quiz.options == null || quiz.options.Length == 0)
        {
            completeCallback?.Invoke(false);
            return;
        }

        currentQuiz = quiz;
        onComplete = completeCallback;
        showRewardText = showRewards;
        feedbackText.text = string.Empty;

        speakerText.text = quiz.speakerName;
        speakerText.color = quiz.speakerColor;
        questionText.text = quiz.question;

        shuffledIndices = new int[quiz.options.Length];
        for (int i = 0; i < shuffledIndices.Length; i++)
            shuffledIndices[i] = i;
        Shuffle(shuffledIndices);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool visible = i < quiz.options.Length;
            optionButtons[i].gameObject.SetActive(visible);
            if (!visible) continue;
            optionLabels[i].text = $"{(char)('A' + i)}) {quiz.options[shuffledIndices[i]]}";
            optionButtons[i].interactable = true;
        }

        panel.SetActive(true);
    }

    public void Hide()
    {
        if (onComplete != null)
        {
            Action<bool> callback = onComplete;
            onComplete = null;
            callback.Invoke(false);
        }

        if (panel != null) panel.SetActive(false);
        currentQuiz = null;
    }

    private void OnOptionClicked(int displayIndex)
    {
        if (currentQuiz == null || shuffledIndices == null) return;
        if (displayIndex < 0 || displayIndex >= shuffledIndices.Length) return;

        int chosenOriginal = shuffledIndices[displayIndex];
        bool correct = chosenOriginal == currentQuiz.correctIndex;

        foreach (Button btn in optionButtons)
            btn.interactable = false;

        feedbackText.text = correct
            ? currentQuiz.correctFeedback + (showRewardText && !string.IsNullOrEmpty(currentQuiz.rewardDescription) ? $" ({currentQuiz.rewardDescription})" : "")
            : currentQuiz.wrongFeedback;

        Action<bool> callback = onComplete;
        onComplete = null;
        callback?.Invoke(correct);
    }

    private static void Shuffle(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    private Text CreateLabel(string name, Transform parent, int size, FontStyle style,
        Vector2 anchorMin, Vector2 anchorMax, TextAnchor alignment)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text label = obj.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.fontStyle = style;
        label.alignment = alignment;
        label.color = Color.white;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return label;
    }

    private Button CreateActionButton(string name, Transform parent, string labelText,
        Vector2 anchorMin, Vector2 anchorMax, Action onClick)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.18f, 0.14f, 0.22f, 0.95f);
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => onClick());
        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.anchorMin = anchorMin;
        btnRect.anchorMax = anchorMax;
        btnRect.offsetMin = Vector2.zero;
        btnRect.offsetMax = Vector2.zero;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(btnObj.transform, false);
        Text label = labelObj.AddComponent<Text>();
        label.font = font;
        label.fontSize = 18;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(0.85f, 0.8f, 0.95f);
        label.text = labelText;
        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        return btn;
    }
}
