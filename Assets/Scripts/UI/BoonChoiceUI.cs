// Pause overlay letting the player pick one of three reward items.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoonChoiceUI : MonoBehaviour
{
    public static BoonChoiceUI Instance { get; private set; }

    private GameObject panel;
    private Text titleText;
    private Button[] optionButtons;
    private Text[] optionLabels;
    private Font font;
    private Action<ItemData> onChosen;
    private IReadOnlyList<ItemData> currentChoices;

    public bool IsVisible => panel != null && panel.activeSelf;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        BuildIfMissing();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void BuildIfMissing()
    {
        if (panel != null) return;

        font = UIStyle.GetFont();
        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("BoonCanvas", 260);

        panel = new GameObject("BoonPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.03f, 0.04f, 0.1f, 0.94f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.12f, 0.12f);
        panelRect.anchorMax = new Vector2(0.88f, 0.88f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        titleText = CreateLabel("Title", panel.transform, 30, FontStyle.Bold,
            new Vector2(0.05f, 0.82f), new Vector2(0.95f, 0.96f), TextAnchor.MiddleCenter);
        titleText.text = "Choose a Boon";

        optionButtons = new Button[3];
        optionLabels = new Text[3];
        for (int i = 0; i < 3; i++)
        {
            float xMin = 0.04f + i * 0.32f;
            float xMax = xMin + 0.3f;
            GameObject btnObj = new GameObject($"Boon_{i}");
            btnObj.transform.SetParent(panel.transform, false);
            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(0.1f, 0.14f, 0.22f, 0.98f);
            Button btn = btnObj.AddComponent<Button>();
            int captured = i;
            btn.onClick.AddListener(() => ChooseIndex(captured));
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(xMin, 0.12f);
            btnRect.anchorMax = new Vector2(xMax, 0.78f);
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;

            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(btnObj.transform, false);
            Text label = labelObj.AddComponent<Text>();
            label.font = font;
            label.fontSize = 18;
            label.alignment = TextAnchor.UpperLeft;
            label.color = Color.white;
            label.supportRichText = true;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(12f, 12f);
            labelRect.offsetMax = new Vector2(-12f, -12f);

            optionButtons[i] = btn;
            optionLabels[i] = label;
        }

        panel.SetActive(false);
    }

    public void PresentChoices(IReadOnlyList<ItemData> choices, Action<ItemData> onPick)
    {
        BuildIfMissing();
        if (choices == null || choices.Count == 0)
        {
            onPick?.Invoke(null);
            return;
        }

        currentChoices = choices;
        onChosen = onPick;
        titleText.text = "Room Cleared - Choose a Boon";

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool visible = i < choices.Count;
            optionButtons[i].gameObject.SetActive(visible);
            if (!visible) continue;

            ItemData item = choices[i];
            if (item == null)
            {
                optionButtons[i].gameObject.SetActive(false);
                continue;
            }

            Color rarityColor = GetRarityColor(item.rarity);
            optionLabels[i].color = Color.white;
            optionLabels[i].text =
                $"<b>{item.itemName}</b>\n<size=14><color=#{ColorUtility.ToHtmlStringRGB(rarityColor)}>{item.rarity}</color></size>\n\n" +
                $"{item.mechanicalDescription}\n\n<i>{item.flavorDescription}</i>";
        }

        panel.SetActive(true);
        GameplayStateManager.Instance?.SetBoonChoiceActive(true);
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        onChosen = null;
        currentChoices = null;
        GameplayStateManager.Instance?.SetBoonChoiceActive(false);
    }

    public void ChooseIndex(int index)
    {
        if (onChosen == null || currentChoices == null) return;
        if (index < 0 || index >= currentChoices.Count) return;

        ItemData chosen = currentChoices[index];
        Action<ItemData> callback = onChosen;
        Hide();
        callback?.Invoke(chosen);
    }

    private static Color GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Uncommon: return new Color(0.4f, 0.9f, 0.5f);
            case ItemRarity.Rare: return new Color(0.45f, 0.65f, 1f);
            case ItemRarity.Legendary: return new Color(1f, 0.75f, 0.25f);
            default: return new Color(0.85f, 0.85f, 0.85f);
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
        label.supportRichText = true;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return label;
    }
}
