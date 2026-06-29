// Hub forge menu for spending fragments on permanent stat upgrades.
using UnityEngine;
using UnityEngine.UI;

public class HubUpgradeShop : MonoBehaviour
{
    public static HubUpgradeShop Instance { get; private set; }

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

    public void Toggle()
    {
        if (isOpen) Hide();
        else Show();
    }

    public void Show()
    {
        BuildIfMissing();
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

        int fragments = MetaProgressSave.AvailableFragments();
        int hp = MetaProgressSave.Data.maxHealthUpgradeLevel;
        int dmg = MetaProgressSave.Data.damageUpgradeLevel;
        int spd = MetaProgressSave.Data.speedUpgradeLevel;
        int dash = MetaProgressSave.Data.dashUpgradeLevel;
        bool hasVolatile = MetaProgressSave.IsWeaponUnlocked("volatile_edge");
        int secret = MetaProgressSave.GetSecretMinigameProgress();

        contentText.text =
            $"<b>FRAGMENT FORGE</b>\n" +
            $"Available fragments: <color=#88ddff>{fragments}</color>\n\n" +
            $"<b>PERMANENT UPGRADES</b>\n" +
            $"Max Health (+15 HP): Lv {hp} | Cost {GetHpCost(hp)}\n" +
            $"Damage (+5%): Lv {dmg} | Cost {GetDmgCost(dmg)}\n" +
            $"Move Speed (+6%): Lv {spd} | Cost {GetSpeedCost(spd)}\n" +
            $"Dash Recovery (+7% faster): Lv {dash} | Cost {GetDashCost(dash)}\n\n" +
            $"<b>WEAPONS</b>\n" +
            $"Syntax Bow: {(MetaProgressSave.IsWeaponUnlocked("bow") ? "Owned" : $"Cost {80}")}\n" +
            $"Warhammer: {(MetaProgressSave.IsWeaponUnlocked("hammer") ? "Owned" : $"Cost {100}")}\n" +
            $"Volatile Edge: {(hasVolatile ? "Owned (secret blade)" : $"Forge {180} frags OR {secret}/{MetaProgressSave.SecretMinigamesRequired} Crucible masteries")}\n\n" +
            "<i>Spend memory fragments on permanent power. Volatile Edge is also unlocked via Compiler's Crucible.</i>";
    }

    private static int GetHpCost(int level) => 25 + level * 15;
    private static int GetDmgCost(int level) => 30 + level * 20;
    private static int GetSpeedCost(int level) => 28 + level * 18;
    private static int GetDashCost(int level) => 32 + level * 16;

    private void BuildIfMissing()
    {
        if (panel != null) return;

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("UpgradeShopCanvas", 190);
        panel = new GameObject("UpgradePanel");
        panel.transform.SetParent(canvas.transform, false);
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.6f);
        UIStyle.Stretch(panel);

        GameObject box = new GameObject("Box");
        box.transform.SetParent(panel.transform, false);
        Image boxBg = box.AddComponent<Image>();
        boxBg.color = new Color(0.1f, 0.08f, 0.06f, 0.98f);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
        boxRect.sizeDelta = new Vector2(560f, 620f);

        Font font = UIStyle.GetFont();
        UIStyle.CreateCenteredLabel(box.transform, font, "BLOCH'S FORGE", 28, new Color(1f, 0.75f, 0.4f), 280f);

        GameObject textObj = new GameObject("Content");
        textObj.transform.SetParent(box.transform, false);
        contentText = textObj.AddComponent<Text>();
        contentText.font = font;
        contentText.fontSize = 17;
        contentText.alignment = TextAnchor.UpperLeft;
        contentText.supportRichText = true;
        contentText.horizontalOverflow = HorizontalWrapMode.Wrap;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.08f, 0.48f);
        textRect.anchorMax = new Vector2(0.92f, 0.9f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        float y = 0.38f;
        UIStyle.CreateButton(box.transform, font, "+ Max Health", new Vector2(0.27f, y), BuyHealth, new Color(0.25f, 0.55f, 0.35f));
        UIStyle.CreateButton(box.transform, font, "+ Damage", new Vector2(0.73f, y), BuyDamage, new Color(0.55f, 0.3f, 0.25f));
        y -= 0.08f;
        UIStyle.CreateButton(box.transform, font, "+ Move Speed", new Vector2(0.27f, y), BuySpeed, new Color(0.25f, 0.4f, 0.55f));
        UIStyle.CreateButton(box.transform, font, "+ Dash Recovery", new Vector2(0.73f, y), BuyDash, new Color(0.4f, 0.3f, 0.55f));
        y -= 0.08f;
        UIStyle.CreateButton(box.transform, font, "Unlock Bow", new Vector2(0.27f, y), BuyBow, new Color(0.3f, 0.45f, 0.55f));
        UIStyle.CreateButton(box.transform, font, "Unlock Warhammer", new Vector2(0.73f, y), BuyHammer, new Color(0.45f, 0.35f, 0.25f));
        y -= 0.08f;
        UIStyle.CreateButton(box.transform, font, "Forge Volatile Edge", new Vector2(0.5f, y), BuyVolatileEdge, new Color(0.2f, 0.55f, 0.65f));

        UIStyle.CreateButton(box.transform, font, "CLOSE", new Vector2(0.5f, 0.04f), Hide, new Color(0.3f, 0.3f, 0.35f));
    }

    private void BuyHealth()
    {
        int cost = GetHpCost(MetaProgressSave.Data.maxHealthUpgradeLevel);
        if (!MetaProgressSave.TrySpendFragments(cost)) return;
        MetaProgressSave.Data.maxHealthUpgradeLevel++;
        MetaProgressSave.Save();
        ApplyPlayerUpgrades();
        Refresh();
    }

    private void BuyDamage()
    {
        int cost = GetDmgCost(MetaProgressSave.Data.damageUpgradeLevel);
        if (!MetaProgressSave.TrySpendFragments(cost)) return;
        MetaProgressSave.Data.damageUpgradeLevel++;
        MetaProgressSave.Save();
        Refresh();
    }

    private void BuySpeed()
    {
        int cost = GetSpeedCost(MetaProgressSave.Data.speedUpgradeLevel);
        if (!MetaProgressSave.TrySpendFragments(cost)) return;
        MetaProgressSave.Data.speedUpgradeLevel++;
        MetaProgressSave.Save();
        Refresh();
    }

    private void BuyDash()
    {
        int cost = GetDashCost(MetaProgressSave.Data.dashUpgradeLevel);
        if (!MetaProgressSave.TrySpendFragments(cost)) return;
        MetaProgressSave.Data.dashUpgradeLevel++;
        MetaProgressSave.Save();
        Refresh();
    }

    private void BuyBow()
    {
        if (MetaProgressSave.IsWeaponUnlocked("bow")) return;
        if (!MetaProgressSave.TrySpendFragments(80)) return;
        MetaProgressSave.UnlockWeapon("bow");
        RefreshWeapons();
        Refresh();
    }

    private void BuyHammer()
    {
        if (MetaProgressSave.IsWeaponUnlocked("hammer")) return;
        if (!MetaProgressSave.TrySpendFragments(100)) return;
        MetaProgressSave.UnlockWeapon("hammer");
        RefreshWeapons();
        Refresh();
    }

    private void BuyVolatileEdge()
    {
        if (MetaProgressSave.IsWeaponUnlocked("volatile_edge")) return;
        if (!MetaProgressSave.TrySpendFragments(180)) return;
        MetaProgressSave.UnlockWeapon("volatile_edge");
        RefreshWeapons();
        Refresh();
    }

    private static void ApplyPlayerUpgrades()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        player.GetComponent<Health>()?.ApplyMetaBonuses();
        player.GetComponent<Health>()?.ResetToFull();
    }

    private static void RefreshWeapons()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        player?.GetComponent<WeaponController>()?.ApplySavedLoadout();
    }
}
