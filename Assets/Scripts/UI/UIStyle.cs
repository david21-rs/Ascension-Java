// Shared helpers for runtime UI fonts, canvases, and styled widgets.
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class UIStyle
{
    private static Sprite whiteSprite;

    public static Font GetFont() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;

        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return whiteSprite;
    }

    public static Canvas CreateOverlayCanvas(string name, int sortOrder = 100)
        => GetOrCreateNamedOverlayCanvas(name, sortOrder);

    public static Canvas GetOrCreateNamedOverlayCanvas(string name, int sortOrder = 100)
    {
        GameObject existingObj = GameObject.Find(name);
        if (existingObj != null && existingObj.TryGetComponent(out Canvas existing))
        {
            existing.renderMode = RenderMode.ScreenSpaceOverlay;
            existing.sortingOrder = sortOrder;
            if (existing.transform.localScale == Vector3.zero)
                existing.transform.localScale = Vector3.one;
            return existing;
        }

        GameObject canvasObj = new GameObject(name);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortOrder;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();
        EnsureEventSystem();
        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null)
            return;

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    public static void Stretch(GameObject obj)
    {
        if (obj == null) return;

        if (!obj.TryGetComponent(out RectTransform rect))
            rect = obj.AddComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static Text CreateCenteredLabel(Transform parent, Font font, string text, int size, Color color, float y)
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
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(380f, 50f);
        rect.anchoredPosition = new Vector2(0f, y);
        return label;
    }

    public static Button CreateButton(Transform parent, Font font, string label, Vector2 anchor,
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
        rect.sizeDelta = new Vector2(280f, 44f);
        rect.anchoredPosition = Vector2.zero;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = 22;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontStyle = FontStyle.Bold;
        Stretch(textObj);
        return btn;
    }

    public static Toggle CreateToggle(Transform parent, Font font, string label, Vector2 anchor)
    {
        GameObject row = new GameObject("ToggleRow");
        row.transform.SetParent(parent, false);
        RectTransform rowRect = row.AddComponent<RectTransform>();
        rowRect.anchorMin = rowRect.anchorMax = anchor;
        rowRect.sizeDelta = new Vector2(300f, 32f);

        GameObject toggleObj = new GameObject("Toggle");
        toggleObj.transform.SetParent(row.transform, false);
        Toggle toggle = toggleObj.AddComponent<Toggle>();
        Image bg = toggleObj.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.17f, 0.22f);
        RectTransform tRect = toggleObj.GetComponent<RectTransform>();
        tRect.anchorMin = new Vector2(0f, 0.5f);
        tRect.anchorMax = new Vector2(0f, 0.5f);
        tRect.pivot = new Vector2(0f, 0.5f);
        tRect.sizeDelta = new Vector2(24f, 24f);

        GameObject check = new GameObject("Check");
        check.transform.SetParent(toggleObj.transform, false);
        Image checkImg = check.AddComponent<Image>();
        checkImg.color = new Color(0.4f, 0.9f, 0.5f);
        Stretch(check);
        toggle.graphic = checkImg;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(row.transform, false);
        Text txt = labelObj.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = 18;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = Color.white;
        RectTransform lRect = labelObj.GetComponent<RectTransform>();
        lRect.anchorMin = new Vector2(0f, 0f);
        lRect.anchorMax = new Vector2(1f, 1f);
        lRect.offsetMin = new Vector2(34f, 0f);
        lRect.offsetMax = Vector2.zero;

        return toggle;
    }

    public static InputField CreateInputField(Transform parent, Font font, string placeholder, Vector2 anchor, Vector2 size)
    {
        GameObject root = new GameObject("InputField");
        root.transform.SetParent(parent, false);
        Image bg = root.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.12f, 0.18f);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        GameObject textArea = new GameObject("TextArea");
        textArea.transform.SetParent(root.transform, false);
        RectTransform textAreaRect = textArea.AddComponent<RectTransform>();
        textAreaRect.anchorMin = Vector2.zero;
        textAreaRect.anchorMax = Vector2.one;
        textAreaRect.offsetMin = new Vector2(10f, 6f);
        textAreaRect.offsetMax = new Vector2(-10f, -6f);

        GameObject placeholderObj = new GameObject("Placeholder");
        placeholderObj.transform.SetParent(textArea.transform, false);
        Text placeholderText = placeholderObj.AddComponent<Text>();
        placeholderText.font = font;
        placeholderText.text = placeholder;
        placeholderText.fontSize = 16;
        placeholderText.fontStyle = FontStyle.Italic;
        placeholderText.alignment = TextAnchor.MiddleLeft;
        placeholderText.color = new Color(0.55f, 0.6f, 0.68f);
        Stretch(placeholderObj);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(textArea.transform, false);
        Text textComponent = textObj.AddComponent<Text>();
        textComponent.font = font;
        textComponent.fontSize = 16;
        textComponent.alignment = TextAnchor.MiddleLeft;
        textComponent.color = Color.white;
        textComponent.supportRichText = false;
        Stretch(textObj);

        InputField input = root.AddComponent<InputField>();
        input.textComponent = textComponent;
        input.placeholder = placeholderText;
        input.lineType = InputField.LineType.SingleLine;
        input.characterLimit = 32;
        input.contentType = InputField.ContentType.Standard;

        return input;
    }
}
