// In-game codex panel toggled with C to browse unlocked lore.
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CodexUI : MonoBehaviour
{
    private GameObject panel;
    private Text listText;
    private Text detailText;
    private bool isOpen;
    private string selectedId;

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.cKey.wasPressedThisFrame)
            return;

        if (GameplayStateManager.Instance != null && GameplayStateManager.Instance.IsMainMenuActive)
            return;

        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsPlaying)
            return;

        if (GameplayStateManager.Instance != null && GameplayStateManager.Instance.IsGameOver)
            return;

        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying)
            return;

        if (JavaMinigameManager.Instance != null && JavaMinigameManager.Instance.IsPlaying)
            return;

        if (GameplayStateManager.Instance != null && GameplayStateManager.Instance.IsDialogueLogOpen)
            return;

        Toggle();
    }

    public void Toggle()
    {
        if (panel == null) BuildPanel();
        if (panel == null) return;

        isOpen = !isOpen;
        panel.SetActive(isOpen);
        GameplayStateManager.Instance?.SetCodexOpen(isOpen);

        if (isOpen) RefreshList();
    }

    public void Close()
    {
        isOpen = false;
        if (panel != null) panel.SetActive(false);
        GameplayStateManager.Instance?.SetCodexOpen(false);
    }

    private void RefreshList()
    {
        if (CodexManager.Instance == null)
        {
            listText.text = "No codex data.";
            detailText.text = string.Empty;
            return;
        }

        StringBuilder sb = new StringBuilder();
        bool any = false;
        foreach (CodexEntry entry in CodexManager.Instance.GetUnlockedEntries())
        {
            any = true;
            sb.AppendLine($"• {entry.title}");
        }

        listText.text = any ? sb.ToString() : "No entries unlocked yet. Defeat enemies to learn.";
        if (any && string.IsNullOrEmpty(selectedId))
            SelectFirstEntry();
        else if (!any)
            detailText.text = string.Empty;
    }

    private void SelectFirstEntry()
    {
        foreach (CodexEntry entry in CodexManager.Instance.GetUnlockedEntries())
        {
            ShowDetail(entry.unlockID);
            break;
        }
    }

    private void ShowDetail(string unlockId)
    {
        selectedId = unlockId;
        CodexEntry entry = CodexManager.Instance?.GetEntry(unlockId);
        if (entry == null)
        {
            detailText.text = "Entry not found.";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<b><size=24>{entry.title}</size></b>");
        sb.AppendLine();
        sb.AppendLine(entry.extendedDetail);
        sb.AppendLine();
        sb.AppendLine($"<b>Example</b>\n<i>{entry.codeSample}</i>");
        sb.AppendLine();
        sb.AppendLine($"<b>Source:</b> {entry.source}");
        detailText.text = sb.ToString();
        RebuildEntryButtons();
    }

    private void RebuildEntryButtons()
    {
        Transform root = panel.transform.Find("Box/EntryButtons");
        if (root == null || CodexManager.Instance == null) return;

        for (int i = root.childCount - 1; i >= 0; i--)
            Destroy(root.GetChild(i).gameObject);

        Font font = UIStyle.GetFont();
        foreach (CodexEntry entry in CodexManager.Instance.GetUnlockedEntries())
        {
            string captured = entry.unlockID;
            Button btn = UIStyle.CreateButton(root, font, entry.title, new Vector2(0.5f, 0.5f),
                () => ShowDetail(captured), new Color(0.16f, 0.2f, 0.3f));
            LayoutElement le = btn.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 38f;
            le.preferredHeight = 38f;
        }
    }

    private void BuildPanel()
    {
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("CodexCanvas", 185);

        panel = new GameObject("CodexPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.04f, 0.07f, 0.95f);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.08f);
        rect.anchorMax = new Vector2(0.9f, 0.92f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        box.AddComponent<RectTransform>();
        UIStyle.Stretch(box);

        Font font = UIStyle.GetFont();
        UIStyle.CreateButton(box.transform, font, "X", new Vector2(0.97f, 0.96f), Close, new Color(0.5f, 0.2f, 0.2f));

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(box.transform, false);
        Text title = titleObj.AddComponent<Text>();
        title.font = font;
        title.text = "CODEX";
        title.fontSize = 30;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.6f, 0.85f, 1f);
        title.alignment = TextAnchor.UpperCenter;
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.92f);
        titleRect.anchorMax = new Vector2(1f, 0.99f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        GameObject listObj = new GameObject("ListSummary");
        listObj.transform.SetParent(box.transform, false);
        listText = listObj.AddComponent<Text>();
        listText.font = font;
        listText.fontSize = 16;
        listText.color = new Color(0.75f, 0.8f, 0.9f);
        listText.alignment = TextAnchor.UpperLeft;
        RectTransform listRect = listObj.GetComponent<RectTransform>();
        listRect.anchorMin = new Vector2(0.04f, 0.82f);
        listRect.anchorMax = new Vector2(0.96f, 0.9f);
        listRect.offsetMin = Vector2.zero;
        listRect.offsetMax = Vector2.zero;

        GameObject buttonsObj = new GameObject("EntryButtons");
        buttonsObj.transform.SetParent(box.transform, false);
        RectTransform buttonsRect = buttonsObj.AddComponent<RectTransform>();
        buttonsRect.anchorMin = new Vector2(0.04f, 0.62f);
        buttonsRect.anchorMax = new Vector2(0.28f, 0.8f);
        buttonsRect.offsetMin = Vector2.zero;
        buttonsRect.offsetMax = Vector2.zero;
        VerticalLayoutGroup vlg = buttonsObj.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 6f;
        vlg.childControlHeight = true;
        vlg.childForceExpandHeight = false;
        vlg.childControlWidth = true;
        vlg.childForceExpandWidth = true;
        buttonsObj.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject detailObj = new GameObject("Detail");
        detailObj.transform.SetParent(box.transform, false);
        detailText = detailObj.AddComponent<Text>();
        detailText.font = font;
        detailText.fontSize = 18;
        detailText.alignment = TextAnchor.UpperLeft;
        detailText.horizontalOverflow = HorizontalWrapMode.Wrap;
        detailText.verticalOverflow = VerticalWrapMode.Overflow;
        detailText.supportRichText = true;
        detailText.color = Color.white;
        RectTransform detailRect = detailObj.GetComponent<RectTransform>();
        detailRect.anchorMin = new Vector2(0.3f, 0.04f);
        detailRect.anchorMax = new Vector2(0.96f, 0.9f);
        detailRect.offsetMin = Vector2.zero;
        detailRect.offsetMax = Vector2.zero;

        panel.SetActive(false);
    }
}
