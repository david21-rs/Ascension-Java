// Tab menu showing the player's current items and equipped weapon.
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BuildOverviewUI : MonoBehaviour
{
    public static BuildOverviewUI Instance { get; private set; }

    private GameObject panel;
    private Text contentText;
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
        if (Keyboard.current == null || !Keyboard.current.tabKey.wasPressedThisFrame)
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
        Refresh();
        GameplayStateManager.Instance?.SetDialogueLogOpen(true);
    }

    public void Hide()
    {
        isOpen = false;
        if (panel != null) panel.SetActive(false);
        GameplayStateManager.Instance?.SetDialogueLogOpen(false);
    }

    private void Refresh()
    {
        if (contentText == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>CURRENT BUILD</b>");
        sb.AppendLine();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            contentText.text = "No player data.";
            return;
        }

        WeaponController weapons = player.GetComponent<WeaponController>();
        if (weapons != null && weapons.CurrentWeapon != null)
        {
            WeaponData w = weapons.CurrentWeapon;
            sb.AppendLine($"<b>Weapon:</b> {w.weaponName}");
            sb.AppendLine(w.description);
            sb.AppendLine($"<i>Heavy (Right Click): {w.castName}. {w.castDescription}</i>");
            sb.AppendLine();
        }

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        if (inventory == null || inventory.Items.Count == 0)
        {
            sb.AppendLine("No items equipped yet.");
        }
        else
        {
            sb.AppendLine("<b>Items</b>");
            foreach (ItemData item in inventory.Items)
            {
                if (item == null) continue;
                sb.AppendLine($"• <b>{item.itemName}</b> ({item.rarity})");
                sb.AppendLine($"  {item.mechanicalDescription}");
                sb.AppendLine($"  <i>{item.javaConceptSummary}</i>");
                sb.AppendLine();
            }
        }

        sb.AppendLine($"<color=#88ccff>Fragments (lifetime): {MetaProgressSave.AvailableFragments()}</color>");
        sb.AppendLine($"HP bonus: +{MetaProgressSave.GetMaxHealthBonus()} | Damage: +{Mathf.RoundToInt((MetaProgressSave.GetDamageMultiplier() - 1f) * 100f)}%");
        sb.AppendLine($"Speed: +{Mathf.RoundToInt((MetaProgressSave.GetSpeedMultiplier() - 1f) * 100f)}% | Dash: +{Mathf.RoundToInt((1f - MetaProgressSave.GetDashCooldownMultiplier()) * 100f)}% recovery");

        contentText.text = sb.ToString();
    }

    private void BuildIfMissing()
    {
        if (panel != null) return;

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("BuildOverviewCanvas", 175);
        panel = new GameObject("BuildPanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.55f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.07f, 0.1f, 0.15f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(560f, 500f);

        Font font = UIStyle.GetFont();
        UIStyle.CreateCenteredLabel(box.transform, font, "BUILD OVERVIEW", 28, new Color(0.55f, 0.9f, 0.75f), 210f);

        GameObject textObj = new GameObject("Content");
        textObj.transform.SetParent(box.transform, false);
        contentText = textObj.AddComponent<Text>();
        contentText.font = font;
        contentText.fontSize = 17;
        contentText.alignment = TextAnchor.UpperLeft;
        contentText.color = new Color(0.9f, 0.92f, 0.96f);
        contentText.supportRichText = true;
        contentText.horizontalOverflow = HorizontalWrapMode.Wrap;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.06f, 0.12f);
        textRect.anchorMax = new Vector2(0.94f, 0.86f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        UIStyle.CreateButton(box.transform, font, "CLOSE (Tab)", new Vector2(0.5f, 0.04f), Hide, new Color(0.25f, 0.35f, 0.3f));
    }
}
