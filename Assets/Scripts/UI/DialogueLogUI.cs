// Journal panel toggled with J to replay past dialogue sequences.
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DialogueLogUI : MonoBehaviour
{
    public static DialogueLogUI Instance { get; private set; }

    private GameObject panel;
    private Text detailText;
    private Transform listRoot;
    private GameObject replayFooterRow;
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

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.jKey.wasPressedThisFrame)
            return;

        if (GameplayStateManager.Instance != null
            && (GameplayStateManager.Instance.IsMainMenuActive || GameplayStateManager.Instance.IsGameOver))
            return;

        if (DialogueRunner.Instance != null && DialogueRunner.Instance.IsPlaying)
            return;

        if (QuizManager.Instance != null && QuizManager.Instance.IsPlaying)
            return;

        if (JavaMinigameManager.Instance != null && JavaMinigameManager.Instance.IsPlaying)
            return;

        Toggle();
    }

    public void Toggle()
    {
        if (isOpen) Hide();
        else Show();
    }

    public void Show()
    {
        BuildIfMissing();
        if (panel == null) return;

        isOpen = true;
        panel.SetActive(true);
        RefreshList();
        GameplayStateManager.Instance?.SetDialogueLogOpen(true);
    }

    public void Hide()
    {
        isOpen = false;
        if (panel != null) panel.SetActive(false);
        GameplayStateManager.Instance?.SetDialogueLogOpen(false);
    }

    private void RefreshList()
    {
        if (listRoot == null) return;

        for (int i = listRoot.childCount - 1; i >= 0; i--)
            Destroy(listRoot.GetChild(i).gameObject);

        CreateSectionHeader("CONVERSATIONS");
        var entries = DialogueHistory.Entries;
        if (entries.Count == 0)
            CreateInfoRow("No conversations yet.");
        else
        {
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                DialogueHistory.Entry entry = entries[i];
                string capturedId = entry.TriggerId;
                CreateClickRow(entry.DisplayName, () => ShowConversationDetail(capturedId));
            }
        }

        CreateSectionHeader("CODEX ENTRIES");
        if (CodexManager.Instance == null)
            CreateInfoRow("No codex data.");
        else
        {
            bool anyCodex = false;
            foreach (CodexEntry entry in CodexManager.Instance.GetUnlockedEntries())
            {
                anyCodex = true;
                string captured = entry.unlockID;
                CreateClickRow(entry.title, () => ShowCodexDetail(captured));
            }
            if (!anyCodex)
                CreateInfoRow("Defeat enemies to unlock codex entries.");
        }

        CreateSectionHeader("ITEMS");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerInventory inventory = player != null ? player.GetComponent<PlayerInventory>() : null;
        if (inventory == null || inventory.Items.Count == 0)
            CreateInfoRow("No items yet. Clear rooms to earn boons.");
        else
        {
            foreach (ItemData item in inventory.Items)
            {
                if (item == null) continue;
                ItemData capturedItem = item;
                CreateClickRow(item.itemName, () => ShowItemDetail(capturedItem));
            }
        }

        if (detailText != null)
            detailText.text = "<i>Select an entry for a detailed overview.</i>";

        ClearReplayFooter();
    }

    private void ShowConversationDetail(string triggerId)
    {
        if (detailText == null) return;
        ClearReplayFooter();

        string detail = DialogueRunner.Instance?.GetSequenceDetail(triggerId);
        detailText.text = string.IsNullOrEmpty(detail)
            ? "No detail available for this conversation."
            : detail + "\n\n<i>Press Replay below to watch it again.</i>";

        CreateReplayFooter(triggerId);
    }

    private void ClearReplayFooter()
    {
        if (replayFooterRow != null)
        {
            Destroy(replayFooterRow);
            replayFooterRow = null;
        }
    }

    private void ShowCodexDetail(string unlockId)
    {
        if (detailText == null) return;
        CodexEntry entry = CodexManager.Instance?.GetEntry(unlockId);
        if (entry == null)
        {
            detailText.text = "Codex entry not found.";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<b><size=22>{entry.title}</size></b>");
        sb.AppendLine();
        sb.AppendLine(entry.extendedDetail);
        sb.AppendLine();
        sb.AppendLine($"<b>Example</b>\n<i>{entry.codeSample}</i>");
        sb.AppendLine();
        sb.AppendLine($"<b>Source:</b> {entry.source}");
        detailText.text = sb.ToString();
    }

    private void ShowItemDetail(ItemData item)
    {
        if (detailText == null || item == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<b><size=22>{item.itemName}</size></b> ({item.rarity})");
        sb.AppendLine();
        sb.AppendLine(item.flavorDescription);
        sb.AppendLine();
        sb.AppendLine($"<b>In combat:</b> {item.mechanicalDescription}");
        sb.AppendLine();
        sb.AppendLine($"<b>Java concept:</b> {item.javaConceptSummary}");
        sb.AppendLine();
        sb.AppendLine($"<b>Reference:</b> {item.academicSource}");
        detailText.text = sb.ToString();
    }

    private void CreateReplayFooter(string triggerId)
    {
        if (listRoot == null) return;
        ClearReplayFooter();

        replayFooterRow = new GameObject("ReplayFooter");
        replayFooterRow.transform.SetParent(listRoot, false);
        Image bg = replayFooterRow.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.28f, 0.38f, 0.98f);
        Button btn = replayFooterRow.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.onClick.AddListener(() =>
        {
            Hide();
            DialogueRunner.Instance?.ReplaySequence(triggerId);
        });
        LayoutElement le = replayFooterRow.AddComponent<LayoutElement>();
        le.minHeight = 44f;
        le.preferredHeight = 44f;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(replayFooterRow.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = UIStyle.GetFont();
        txt.text = ">> Replay conversation";
        txt.fontSize = 17;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = new Color(0.7f, 0.9f, 1f);
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);
    }

    private void CreateSectionHeader(string label)
    {
        GameObject row = new GameObject("Header");
        row.transform.SetParent(listRoot, false);
        Text txt = row.AddComponent<Text>();
        txt.font = UIStyle.GetFont();
        txt.text = label;
        txt.fontSize = 14;
        txt.fontStyle = FontStyle.Bold;
        txt.color = new Color(0.55f, 0.75f, 1f);
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 26f;
        le.preferredHeight = 26f;
    }

    private void CreateInfoRow(string text)
    {
        GameObject row = new GameObject("Info");
        row.transform.SetParent(listRoot, false);
        Text txt = row.AddComponent<Text>();
        txt.font = UIStyle.GetFont();
        txt.text = text;
        txt.fontSize = 15;
        txt.color = new Color(0.75f, 0.78f, 0.85f);
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 28f;
        le.preferredHeight = 28f;
    }

    private void CreateClickRow(string label, UnityEngine.Events.UnityAction onClick)
    {
        GameObject row = new GameObject("Row");
        row.transform.SetParent(listRoot, false);
        Image bg = row.AddComponent<Image>();
        bg.color = new Color(0.14f, 0.17f, 0.24f, 0.95f);
        Button btn = row.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.onClick.AddListener(onClick);
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 40f;
        le.preferredHeight = 40f;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(row.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = UIStyle.GetFont();
        txt.text = label;
        txt.fontSize = 17;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = Color.white;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);
    }

    private void BuildIfMissing()
    {
        if (panel != null) return;

        UIStyle.EnsureEventSystem();
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("DialogueLogCanvas", 180);

        panel = new GameObject("JournalPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.55f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.07f, 0.09f, 0.14f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(900f, 560f);

        Font font = UIStyle.GetFont();
        UIStyle.CreateCenteredLabel(box.transform, font, "JOURNAL", 30, new Color(0.6f, 0.85f, 1f), 240f);

        GameObject scrollObj = new GameObject("ScrollView");
        scrollObj.transform.SetParent(box.transform, false);
        RectTransform scrollRect = scrollObj.AddComponent<RectTransform>();
        scrollRect.anchorMin = new Vector2(0.04f, 0.1f);
        scrollRect.anchorMax = new Vector2(0.38f, 0.88f);
        scrollRect.offsetMin = Vector2.zero;
        scrollRect.offsetMax = Vector2.zero;

        ScrollRect scroll = scrollObj.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;

        GameObject viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        Image viewportMask = viewport.AddComponent<Image>();
        viewportMask.color = new Color(0.05f, 0.06f, 0.1f, 0.5f);
        Mask mask = viewport.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        UIStyle.Stretch(viewport);

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 6f;
        layout.padding = new RectOffset(6, 6, 6, 6);
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = viewportRect;
        scroll.content = content.GetComponent<RectTransform>();
        listRoot = content.transform;

        GameObject detailObj = new GameObject("Detail");
        detailObj.transform.SetParent(box.transform, false);
        detailText = detailObj.AddComponent<Text>();
        detailText.font = font;
        detailText.fontSize = 16;
        detailText.alignment = TextAnchor.UpperLeft;
        detailText.color = new Color(0.88f, 0.9f, 0.95f);
        detailText.supportRichText = true;
        detailText.horizontalOverflow = HorizontalWrapMode.Wrap;
        RectTransform detailRect = detailObj.GetComponent<RectTransform>();
        detailRect.anchorMin = new Vector2(0.42f, 0.1f);
        detailRect.anchorMax = new Vector2(0.96f, 0.88f);
        detailRect.offsetMin = Vector2.zero;
        detailRect.offsetMax = Vector2.zero;

        UIStyle.CreateButton(box.transform, font, "CLOSE", new Vector2(0.5f, 0.03f), Hide, new Color(0.25f, 0.3f, 0.4f));
    }
}
