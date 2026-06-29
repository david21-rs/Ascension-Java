// Pause menu with resume, settings, and return-to-hub options.
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PauseMenuUI : MonoBehaviour
{
    public static PauseMenuUI Instance { get; private set; }

    private GameObject panel;
    private Toggle easyModeToggle;
    private InputField devCodeInput;
    private bool isOpen;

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

        if (FindAnyObjectByType<DevSkipMenu>() == null)
            new GameObject("DevSkipMenu").AddComponent<DevSkipMenu>();
    }

    void Update()
    {
        if (GameplayStateManager.Instance != null && GameplayStateManager.Instance.IsMainMenuActive)
            return;

        if (DevSkipMenu.Instance != null && DevSkipMenu.Instance.IsOpen)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                DevSkipMenu.Instance.Hide();
            return;
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            TogglePause();

        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame
            && GameplayStateManager.Instance != null
            && !GameplayStateManager.Instance.IsDialogueActive
            && !GameplayStateManager.Instance.IsGameOver)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (GameplayStateManager.Instance == null) return;
        if (GameplayStateManager.Instance.IsMainMenuActive) return;
        if (GameplayStateManager.Instance.IsDialogueActive) return;
        if (GameplayStateManager.Instance.IsGameOver) return;

        if (isOpen) Hide();
        else Show();
    }

    public void Show()
    {
        isOpen = true;
        if (panel != null) panel.SetActive(true);
        if (easyModeToggle != null) easyModeToggle.isOn = GameSettings.EasyMode;
        if (devCodeInput != null)
        {
            devCodeInput.text = "";
            devCodeInput.ActivateInputField();
        }
        GameplayStateManager.Instance?.SetPauseMenuActive(true);
    }

    public void Hide()
    {
        isOpen = false;
        if (panel != null) panel.SetActive(false);
        if (devCodeInput != null)
            devCodeInput.DeactivateInputField();
        GameplayStateManager.Instance?.SetPauseMenuActive(false);
    }

    private void TrySubmitDevCode()
    {
        if (devCodeInput == null) return;

        string entered = devCodeInput.text.Trim();
        if (!entered.Equals(DevSkipMenu.CheatCode, System.StringComparison.OrdinalIgnoreCase))
            return;

        devCodeInput.text = "";
        DevSkipMenu.Instance?.Show();
    }

    private void BuildUI()
    {
        Canvas canvas = UIStyle.CreateOverlayCanvas("PauseMenuCanvas", 90);

        panel = new GameObject("PausePanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.65f);
        UIStyle.Stretch(panel);

        Font font = UIStyle.GetFont();

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.08f, 0.1f, 0.16f, 0.96f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(420f, 460f);

        UIStyle.CreateCenteredLabel(box.transform, font, "PAUSED", 36, new Color(0.6f, 0.85f, 1f), 175f);
        UIStyle.CreateCenteredLabel(box.transform, font, "Dev skip code", 14, new Color(0.55f, 0.65f, 0.55f), 130f);

        devCodeInput = UIStyle.CreateInputField(
            box.transform, font, DevSkipMenu.CheatCode, new Vector2(0.5f, 0.72f), new Vector2(220f, 36f));
        devCodeInput.onEndEdit.AddListener(_ => TrySubmitDevCode());

        UIStyle.CreateButton(box.transform, font, "GO", new Vector2(0.5f, 0.62f), TrySubmitDevCode, new Color(0.18f, 0.42f, 0.28f));

        UIStyle.CreateButton(box.transform, font, "RESUME", new Vector2(0.5f, 0.52f), Hide, new Color(0.2f, 0.55f, 0.95f));
        UIStyle.CreateButton(box.transform, font, "JOURNAL", new Vector2(0.5f, 0.42f), () =>
        {
            Hide();
            DialogueLogUI.Instance?.Show();
        }, new Color(0.22f, 0.42f, 0.62f));
        UIStyle.CreateButton(box.transform, font, "CONTROLS", new Vector2(0.5f, 0.32f), () =>
        {
            HotkeysUI.Instance?.Show();
        }, new Color(0.28f, 0.38f, 0.52f));
        easyModeToggle = UIStyle.CreateToggle(box.transform, font, "Easy Mode", new Vector2(0.5f, 0.22f));
        easyModeToggle.onValueChanged.AddListener(v => GameSettings.EasyMode = v);
        UIStyle.CreateButton(box.transform, font, "MAIN MENU", new Vector2(0.5f, 0.12f),
            () => GameFlowManager.Instance?.ReturnToMainMenu(), new Color(0.35f, 0.38f, 0.48f));
        UIStyle.CreateButton(box.transform, font, "QUIT", new Vector2(0.5f, 0.02f), () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }, new Color(0.45f, 0.22f, 0.22f));
    }
}
