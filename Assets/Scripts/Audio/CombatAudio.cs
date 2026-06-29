// Thin wrappers that play standard combat sounds through AudioManager.
public static class CombatAudio
{
    public static void PlayPlayerDamaged()
    {
        AudioManager.Instance?.PlayPlayerHit();
    }

    public static void PlayEnemyDamaged()
    {
        AudioManager.Instance?.PlayEnemyHit();
    }
}
