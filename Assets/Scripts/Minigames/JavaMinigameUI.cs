// Panel UI for picking and answering Java coding challenges.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class JavaMinigameUI : MonoBehaviour
{
    private GameObject panel;
    private GameObject pickerView;
    private GameObject challengeView;
    private Transform pickerList;
    private Text headerText;
    private Text codeText;
    private Text questionText;
    private Text feedbackText;
    private Button[] optionButtons;
    private Text[] optionLabels;
    private Font font;

    private JavaMinigameChallenge currentChallenge;
    private Action<bool> onComplete;
    private Action<string> onPickChallenge;
    private int[] shuffledIndices;

    public bool IsVisible => panel != null && panel.activeSelf;

    void Update()
    {
        if (!IsVisible) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            RequestClose();
    }

    public void BuildIfMissing()
    {
        if (panel != null) return;

        font = UIStyle.GetFont();
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("JavaMinigameCanvas", 245);

        panel = new GameObject("JavaMinigamePanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.65f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.05f, 0.08f, 0.12f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(780f, 560f);

        headerText = UIStyle.CreateCenteredLabel(box.transform, font, "COMPILER'S CRUCIBLE",
            28, new Color(0.45f, 0.95f, 1f), 250f);

        pickerView = new GameObject("PickerView");
        pickerView.transform.SetParent(box.transform, false);
        RectTransform pickerRect = pickerView.AddComponent<RectTransform>();
        pickerRect.anchorMin = new Vector2(0.04f, 0.08f);
        pickerRect.anchorMax = new Vector2(0.96f, 0.86f);
        pickerRect.offsetMin = Vector2.zero;
        pickerRect.offsetMax = Vector2.zero;

        GameObject scrollObj = new GameObject("Scroll");
        scrollObj.transform.SetParent(pickerView.transform, false);
        RectTransform scrollRt = scrollObj.AddComponent<RectTransform>();
        UIStyle.Stretch(scrollObj);
        ScrollRect scroll = scrollObj.AddComponent<ScrollRect>();
        scroll.horizontal = false;

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        viewport.AddComponent<Image>().color = new Color(0.03f, 0.05f, 0.08f, 0.6f);
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        UIStyle.Stretch(viewport);

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 6f;
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = true;
        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewportRect;
        scroll.content = content.GetComponent<RectTransform>();
        pickerList = content.transform;

        challengeView = new GameObject("ChallengeView");
        challengeView.transform.SetParent(box.transform, false);
        RectTransform challengeRect = challengeView.AddComponent<RectTransform>();
        challengeRect.anchorMin = new Vector2(0.04f, 0.08f);
        challengeRect.anchorMax = new Vector2(0.96f, 0.86f);
        challengeRect.offsetMin = Vector2.zero;
        challengeRect.offsetMax = Vector2.zero;

        codeText = CreateLabel(challengeView.transform, 16, FontStyle.Normal,
            new Vector2(0f, 0.52f), new Vector2(1f, 1f), TextAnchor.UpperLeft);
        codeText.color = new Color(0.7f, 0.95f, 0.85f);
        codeText.font = font;
        Image codeBg = new GameObject("CodeBg").AddComponent<Image>();
        codeBg.transform.SetParent(challengeView.transform, false);
        codeBg.color = new Color(0.02f, 0.05f, 0.04f, 0.95f);
        RectTransform codeBgRect = codeBg.GetComponent<RectTransform>();
        codeBgRect.anchorMin = new Vector2(0f, 0.52f);
        codeBgRect.anchorMax = new Vector2(1f, 1f);
        codeText.transform.SetParent(codeBg.transform, false);
        RectTransform codeRect = codeText.GetComponent<RectTransform>();
        codeRect.anchorMin = Vector2.zero;
        codeRect.anchorMax = Vector2.one;
        codeRect.offsetMin = new Vector2(12f, 8f);
        codeRect.offsetMax = new Vector2(-12f, -8f);

        questionText = CreateLabel(challengeView.transform, 20, FontStyle.Bold,
            new Vector2(0f, 0.42f), new Vector2(1f, 0.51f), TextAnchor.MiddleLeft);

        optionButtons = new Button[4];
        optionLabels = new Text[4];
        for (int i = 0; i < 4; i++)
        {
            float yMin = 0.3f - i * 0.075f;
            float yMax = yMin + 0.065f;
            GameObject btnObj = new GameObject($"Option_{i}");
            btnObj.transform.SetParent(challengeView.transform, false);
            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(0.1f, 0.18f, 0.22f, 0.95f);
            Button btn = btnObj.AddComponent<Button>();
            int captured = i;
            btn.onClick.AddListener(() => OnOptionClicked(captured));
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0f, yMin);
            btnRect.anchorMax = new Vector2(1f, yMax);
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;

            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(btnObj.transform, false);
            Text label = labelObj.AddComponent<Text>();
            label.font = font;
            label.fontSize = 18;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(12f, 0f);
            labelRect.offsetMax = new Vector2(-12f, 0f);
            optionButtons[i] = btn;
            optionLabels[i] = label;
        }

        feedbackText = CreateLabel(challengeView.transform, 18, FontStyle.Italic,
            new Vector2(0f, 0f), new Vector2(1f, 0.08f), TextAnchor.LowerLeft);
        feedbackText.color = new Color(0.65f, 0.85f, 1f);

        UIStyle.CreateButton(box.transform, font, "CLOSE", new Vector2(0.5f, 0.03f), RequestClose, new Color(0.28f, 0.32f, 0.4f));
        challengeView.SetActive(false);
        panel.SetActive(false);
    }

    public void ShowPicker(Action<string> pickCallback)
    {
        BuildIfMissing();
        onPickChallenge = pickCallback;
        panel.SetActive(true);
        pickerView.SetActive(true);
        challengeView.SetActive(false);
        GameplayStateManager.Instance?.SetDialogueLogOpen(true);
        RefreshPicker();
    }

    public void ShowChallenge(JavaMinigameChallenge challenge, Action<bool> completeCallback)
    {
        BuildIfMissing();
        currentChallenge = challenge;
        onComplete = completeCallback;
        pickerView.SetActive(false);
        challengeView.SetActive(true);
        feedbackText.text = string.Empty;

        headerText.text = $"COMPILER'S CRUCIBLE: {challenge.title}";
        codeText.text = challenge.codeSnippet.Replace("\n", "\n");
        questionText.text = challenge.question;

        shuffledIndices = new int[challenge.options.Length];
        for (int i = 0; i < shuffledIndices.Length; i++) shuffledIndices[i] = i;
        for (int i = shuffledIndices.Length - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (shuffledIndices[i], shuffledIndices[j]) = (shuffledIndices[j], shuffledIndices[i]);
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool visible = i < challenge.options.Length;
            optionButtons[i].gameObject.SetActive(visible);
            if (!visible) continue;
            optionLabels[i].text = $"{(char)('A' + i)}) {challenge.options[shuffledIndices[i]]}";
            optionButtons[i].interactable = true;
        }
    }

    public void RequestClose()
    {
        if (challengeView != null && challengeView.activeSelf && onComplete != null)
        {
            JavaMinigameManager.Instance?.CancelCurrentChallenge();
            return;
        }

        JavaMinigameManager.Instance?.CloseSession();
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        GameplayStateManager.Instance?.SetDialogueLogOpen(false);
        onComplete = null;
        onPickChallenge = null;
        currentChallenge = null;
    }

    private void RefreshPicker()
    {
        for (int i = pickerList.childCount - 1; i >= 0; i--)
            Destroy(pickerList.GetChild(i).gameObject);

        int secretProgress = MetaProgressSave.GetSecretMinigameProgress();
        int secretRequired = MetaProgressSave.SecretMinigamesRequired;
        bool hasSecret = MetaProgressSave.IsWeaponUnlocked("volatile_edge");

        CreatePickerHeader(
            $"Fragments: {MetaProgressSave.AvailableFragments()}  |  " +
            $"Secret weapon: {(hasSecret ? "UNLOCKED" : $"{secretProgress}/{secretRequired} masteries")}");

        foreach (MinigameDifficulty difficulty in Enum.GetValues(typeof(MinigameDifficulty)))
            CreateDifficultyHeader(difficulty);

        foreach (JavaMinigameChallenge challenge in JavaMinigameLibrary.All)
            CreateChallengeRow(challenge);
    }

    private void CreatePickerHeader(string text)
    {
        GameObject row = new GameObject("Header");
        row.transform.SetParent(pickerList, false);
        Text txt = row.AddComponent<Text>();
        txt.font = font;
        txt.text = text;
        txt.fontSize = 16;
        txt.color = new Color(0.75f, 0.85f, 0.95f);
        row.AddComponent<LayoutElement>().minHeight = 28f;
    }

    private void CreateDifficultyHeader(MinigameDifficulty difficulty)
    {
        GameObject row = new GameObject("DiffHeader");
        row.transform.SetParent(pickerList, false);
        Text txt = row.AddComponent<Text>();
        txt.font = font;
        txt.fontStyle = FontStyle.Bold;
        txt.text = DifficultyLabel(difficulty);
        txt.fontSize = 15;
        txt.color = DifficultyColor(difficulty);
        row.AddComponent<LayoutElement>().minHeight = 24f;
    }

    private void CreateChallengeRow(JavaMinigameChallenge challenge)
    {
        bool done = MetaProgressSave.IsMinigameCompleted(challenge.id);
        string label = $"{challenge.title} ({challenge.fragmentReward} frags)" +
                       (challenge.grantsSecretProgress ? " ★" : "") +
                       (done ? "  [DONE]" : "");

        GameObject row = new GameObject("Row");
        row.transform.SetParent(pickerList, false);
        Image bg = row.AddComponent<Image>();
        bg.color = done
            ? new Color(0.12f, 0.14f, 0.16f, 0.7f)
            : new Color(0.1f, 0.2f, 0.24f, 0.95f);
        Button btn = row.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.interactable = !done;
        string captured = challenge.id;
        btn.onClick.AddListener(() => onPickChallenge?.Invoke(captured));
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 38f;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(row.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = 16;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = done ? new Color(0.55f, 0.6f, 0.65f) : Color.white;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);
    }

    private void OnOptionClicked(int displayIndex)
    {
        if (currentChallenge == null || onComplete == null || shuffledIndices == null) return;
        if (displayIndex < 0 || displayIndex >= shuffledIndices.Length) return;

        int chosenOriginal = shuffledIndices[displayIndex];
        bool correct = chosenOriginal == currentChallenge.correctIndex;
        feedbackText.text = correct ? currentChallenge.successFeedback : currentChallenge.failFeedback;
        feedbackText.color = correct ? new Color(0.55f, 1f, 0.7f) : new Color(1f, 0.55f, 0.45f);

        foreach (Button btn in optionButtons)
            btn.interactable = false;

        Action<bool> callback = onComplete;
        onComplete = null;
        callback?.Invoke(correct);
    }

    private static string DifficultyLabel(MinigameDifficulty difficulty)
    {
        return difficulty switch
        {
            MinigameDifficulty.VeryEasy => "VERY EASY",
            MinigameDifficulty.Easy => "EASY",
            MinigameDifficulty.Medium => "MEDIUM",
            MinigameDifficulty.MediumHard => "MEDIUM-HARD  (secret weapon progress)",
            _ => difficulty.ToString()
        };
    }

    private static Color DifficultyColor(MinigameDifficulty difficulty)
    {
        return difficulty switch
        {
            MinigameDifficulty.VeryEasy => new Color(0.55f, 0.9f, 0.65f),
            MinigameDifficulty.Easy => new Color(0.55f, 0.8f, 1f),
            MinigameDifficulty.Medium => new Color(0.9f, 0.75f, 0.45f),
            MinigameDifficulty.MediumHard => new Color(1f, 0.5f, 0.85f),
            _ => Color.white
        };
    }

    private Text CreateLabel(Transform parent, int size, FontStyle style, Vector2 anchorMin, Vector2 anchorMax, TextAnchor align)
    {
        GameObject obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);
        Text txt = obj.AddComponent<Text>();
        txt.font = font;
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.alignment = align;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.color = Color.white;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return txt;
    }
}
