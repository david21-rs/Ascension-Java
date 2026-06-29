// World-space health bar attached above individual enemies.
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2.4f, 0f);
    [SerializeField] private Vector2 barSize = new Vector2(90f, 12f);
    [SerializeField] private bool hideWhenFull = false;

    private Image fillImage;
    private Image borderImage;
    private Text hpText;
    private Canvas canvas;
    private IHealthReadable healthSource;
    private Transform followTarget;
    private StackOverflowEnemy stackEnemy;

    public void Bind(Transform target, IHealthReadable health)
    {
        followTarget = target;
        healthSource = health;
        stackEnemy = target.GetComponent<StackOverflowEnemy>();
        BuildBar();
        Refresh();
    }

    void LateUpdate()
    {
        if (followTarget == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 offset = localOffset;
        if (stackEnemy != null)
            offset.y = stackEnemy.GetBarHeightOffset();

        transform.position = followTarget.position + offset;

        if (Camera.main != null)
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);

        Refresh();
    }

    private void Refresh()
    {
        if (healthSource == null || fillImage == null)
            return;

        float percent = Mathf.Clamp01(healthSource.HealthPercent);
        fillImage.fillAmount = percent;
        fillImage.color = Color.Lerp(new Color(0.95f, 0.2f, 0.2f), new Color(0.3f, 0.9f, 0.45f), percent);

        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(healthSource.CurrentHealth)}";

        if (canvas != null && hideWhenFull)
            canvas.enabled = percent < 0.995f;
    }

    private void BuildBar()
    {
        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = GetComponent<RectTransform>();
        canvasRect.sizeDelta = barSize;
        canvasRect.localScale = Vector3.one * 0.014f;

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(transform, false);
        Image bg = bgObj.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.05f, 0.08f, 0.92f);
        Stretch(bgObj);

        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(bgObj.transform, false);
        borderImage = borderObj.AddComponent<Image>();
        borderImage.color = new Color(0.45f, 0.65f, 0.95f, 0.85f);
        Stretch(borderObj);
        borderObj.GetComponent<RectTransform>().offsetMin = Vector2.zero;
        borderObj.GetComponent<RectTransform>().offsetMax = Vector2.zero;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(bgObj.transform, false);
        fillImage = fillObj.AddComponent<Image>();
        fillImage.sprite = UIStyle.GetWhiteSprite();
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.color = Color.green;
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);

        GameObject textObj = new GameObject("HpText");
        textObj.transform.SetParent(bgObj.transform, false);
        hpText = textObj.AddComponent<Text>();
        hpText.font = UIStyle.GetFont();
        hpText.fontSize = 10;
        hpText.alignment = TextAnchor.MiddleCenter;
        hpText.color = Color.white;
        hpText.fontStyle = FontStyle.Bold;
        Stretch(textObj);
    }

    private static void Stretch(GameObject obj)
    {
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static EnemyHealthBar Attach(Transform enemyTransform, IHealthReadable health)
    {
        GameObject barObj = new GameObject("EnemyHealthBar");
        barObj.AddComponent<Canvas>();
        EnemyHealthBar bar = barObj.AddComponent<EnemyHealthBar>();
        bar.Bind(enemyTransform, health);
        return bar;
    }
}
