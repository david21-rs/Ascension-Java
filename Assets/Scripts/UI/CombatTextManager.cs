// Spawns floating damage numbers and combat callout text in the world.
using UnityEngine;
using UnityEngine.UI;

public enum CombatTextType
{
    DamageDealt,
    DamageTaken,
    EnemyAttack,
    Heal
}

public class CombatTextManager : MonoBehaviour
{
    public static CombatTextManager Instance { get; private set; }

    [Header("Style")]
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float lifetime = 1.2f;
    [SerializeField] private int fontSize = 28;
    [SerializeField] private float worldYOffset = 2f;

    private Font uiFont;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    public static void Show(Vector3 worldPosition, string text, Color color, CombatTextType type = CombatTextType.DamageDealt)
    {
        if (Instance == null)
            return;

        Instance.SpawnText(worldPosition, text, color, type);
    }

    public static void ShowDamage(Vector3 worldPosition, float amount, bool isPlayerTakingDamage = false)
    {
        Color color = isPlayerTakingDamage ? new Color(1f, 0.2f, 0.2f) : new Color(1f, 0.85f, 0.2f);
        Show(worldPosition, Mathf.RoundToInt(amount).ToString(), color,
            isPlayerTakingDamage ? CombatTextType.DamageTaken : CombatTextType.DamageDealt);
    }

    public static void ShowAttackName(Vector3 worldPosition, string attackName)
    {
        Show(worldPosition, attackName, new Color(1f, 0.15f, 0.15f), CombatTextType.EnemyAttack);
    }

    private void SpawnText(Vector3 worldPosition, string text, Color color, CombatTextType type)
    {
        GameObject root = new GameObject("CombatText");
        root.transform.position = worldPosition + Vector3.up * worldYOffset;

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = root.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(4f, 1f);
        canvasRect.localScale = Vector3.one * 0.015f;

        if (Camera.main != null)
            root.transform.rotation = Quaternion.LookRotation(root.transform.position - Camera.main.transform.position);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(root.transform, false);

        Text uiText = textObj.AddComponent<Text>();
        uiText.font = uiFont;
        uiText.text = text;
        uiText.color = color;
        uiText.fontSize = type == CombatTextType.EnemyAttack ? fontSize + 4 : fontSize;
        uiText.fontStyle = FontStyle.Bold;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.horizontalOverflow = HorizontalWrapMode.Overflow;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(400f, 80f);
        textRect.anchoredPosition = Vector2.zero;

        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);

        root.AddComponent<FloatingCombatText>().Initialize(floatSpeed, lifetime);
    }
}
