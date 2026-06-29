// Easy mode toggle persisted in PlayerPrefs with combat multipliers.
using UnityEngine;

public static class GameSettings
{
    private const string EasyModeKey = "SyntaxRealm_EasyMode";

    public static bool EasyMode
    {
        get => PlayerPrefs.GetInt(EasyModeKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(EasyModeKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static float OutgoingDamageMultiplier => EasyMode ? 1.4f : 1f;
    public static float IncomingDamageMultiplier => EasyMode ? 0.55f : 1f;
    public static float EnemyHealthMultiplier => EasyMode ? 0.8f : 1f;
}
