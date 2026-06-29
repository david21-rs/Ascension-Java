// HUD readout for run score, kills, and current floor.
using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    private Text scoreText;
    private RunManager runManager;

    void Start()
    {
        BuildIfMissing();
        TryBind();
    }

    void Update()
    {
        if (runManager == null)
            TryBind();
    }

    private void TryBind()
    {
        if (runManager != null) return;
        runManager = RunManager.Instance;
        if (runManager == null) return;

        runManager.OnScoreChanged += UpdateDisplay;
        UpdateDisplay(runManager.Score, runManager.KillsThisRun, runManager.CurrentFloor);
    }

    void OnDestroy()
    {
        if (runManager != null)
            runManager.OnScoreChanged -= UpdateDisplay;
    }

    private void BuildIfMissing()
    {
        if (scoreText != null) return;

        Canvas canvas = UIStyle.GetOrCreateNamedOverlayCanvas("ScoreCanvas", 120);
        Font font = UIStyle.GetFont();

        GameObject panel = new GameObject("ScorePanel");
        panel.transform.SetParent(canvas.transform, false);
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.07f, 0.12f, 0.75f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -16f);
        panelRect.sizeDelta = new Vector2(320f, 72f);

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panel.transform, false);
        Text title = titleObj.AddComponent<Text>();
        title.font = font;
        title.text = "RUN SCORE";
        title.fontSize = 12;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.UpperCenter;
        title.color = new Color(0.55f, 0.75f, 1f);
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.55f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        GameObject scoreObj = new GameObject("ScoreValue");
        scoreObj.transform.SetParent(panel.transform, false);
        scoreText = scoreObj.AddComponent<Text>();
        scoreText.font = font;
        scoreText.fontSize = 36;
        scoreText.fontStyle = FontStyle.Bold;
        scoreText.alignment = TextAnchor.MiddleCenter;
        scoreText.color = new Color(1f, 0.92f, 0.55f);
        RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = Vector2.zero;
        scoreRect.anchorMax = new Vector2(1f, 0.6f);
        scoreRect.offsetMin = Vector2.zero;
        scoreRect.offsetMax = Vector2.zero;
    }

    private void UpdateDisplay(int score, int kills, int floor)
    {
        if (scoreText != null)
            scoreText.text = score.ToString("N0");
    }
}
