// HUD label for fragment balance while the player is in the hub.
using UnityEngine;
using UnityEngine.UI;

public class CurrencyUI : MonoBehaviour
{
    private Text balanceText;
    private PlayerWallet wallet;

    void Start()
    {
        TryBindWallet();
        BuildIfMissing();
    }

    void Update()
    {
        if (wallet == null)
            TryBindWallet();
        else if (balanceText != null && HubManager.Instance != null && HubManager.Instance.IsPlayerInHub)
            balanceText.text = $"Fragments: {MetaProgressSave.AvailableFragments()}";
    }

    private void TryBindWallet()
    {
        if (wallet != null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        wallet = player.GetComponent<PlayerWallet>();
        if (wallet == null) return;

        wallet.OnBalanceChanged.AddListener(UpdateDisplay);
        UpdateDisplay(wallet.Balance);
    }

    private void BuildIfMissing()
    {
        if (balanceText != null) return;

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("HudCanvas", 110);

        GameObject obj = new GameObject("FragmentCounter");
        obj.transform.SetParent(canvas.transform, false);
        balanceText = obj.AddComponent<Text>();
        balanceText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        balanceText.fontSize = 24;
        balanceText.alignment = TextAnchor.UpperRight;
        balanceText.color = new Color(0.5f, 0.9f, 1f);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.75f, 0.92f);
        rect.anchorMax = new Vector2(0.98f, 0.98f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void UpdateDisplay(int balance)
    {
        if (balanceText == null) return;

        bool inHub = HubManager.Instance != null && HubManager.Instance.IsPlayerInHub;
        if (inHub)
        {
            balanceText.text = $"Fragments: {MetaProgressSave.AvailableFragments()}";
            return;
        }

        balanceText.text = $"Fragments: {balance}";
    }
}
