// Central audio service for music tracks and combat or UI sound effects.
using UnityEngine;

public enum MusicTrack
{
    None,
    MainMenu,
    Hub,
    Dungeon,
    Boss
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] [Range(0f, 1f)] private float masterVolume = 0.85f;
    [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.45f;
    [SerializeField] [Range(0f, 1f)] private float sfxVolume = 0.65f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private MusicTrack currentTrack = MusicTrack.None;

    private AudioClip menuMusic;
    private AudioClip hubMusic;
    private AudioClip dungeonMusic;
    private AudioClip bossMusic;
    private AudioClip uiClickClip;
    private AudioClip playerHitClip;
    private AudioClip enemyHitClip;
    private AudioClip enemyDeathClip;
    private AudioClip bossPhaseClip;
    private AudioClip quizCorrectClip;
    private AudioClip quizWrongClip;
    private AudioClip roomClearClip;
    private AudioClip gunshotClip;
    private AudioClip meleeSwingClip;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildSources();
        BuildClips();
    }

    void OnEnable()
    {
        EnemyEvents.OnEnemyKilled += HandleEnemyKilled;
    }

    void OnDisable()
    {
        EnemyEvents.OnEnemyKilled -= HandleEnemyKilled;
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        RefreshMusicVolume();
    }

    public void PlayMusic(MusicTrack track, bool forceRestart = false)
    {
        AudioClip clip = track switch
        {
            MusicTrack.MainMenu => menuMusic,
            MusicTrack.Hub => hubMusic,
            MusicTrack.Dungeon => dungeonMusic,
            MusicTrack.Boss => bossMusic,
            _ => null
        };

        if (clip == null)
        {
            if (musicSource.isPlaying) musicSource.Stop();
            currentTrack = MusicTrack.None;
            return;
        }

        if (!forceRestart && currentTrack == track && musicSource.isPlaying && musicSource.clip == clip)
            return;

        currentTrack = track;
        musicSource.clip = clip;
        musicSource.loop = true;
        RefreshMusicVolume();
        musicSource.Play();
    }

    public void PlayUiClick() => PlayOneShot(uiClickClip, 0.9f);
    public void PlayPlayerHit() => PlayOneShot(playerHitClip, 1f);
    public void PlayEnemyHit() => PlayOneShot(enemyHitClip, 0.85f);
    public void PlayEnemyDeath() => PlayOneShot(enemyDeathClip, 1f);
    public void PlayBossPhase() => PlayOneShot(bossPhaseClip, 1.05f);
    public void PlayQuizCorrect() => PlayOneShot(quizCorrectClip, 1f);
    public void PlayQuizWrong() => PlayOneShot(quizWrongClip, 1f);
    public void PlayRoomClear() => PlayOneShot(roomClearClip, 1f);
    public void PlayGunshot() => PlayOneShot(gunshotClip, 1f);
    public void PlayMeleeSwing() => PlayOneShot(meleeSwingClip, 0.95f);

    private void HandleEnemyKilled(GameObject enemy)
    {
        if (enemy == null) return;
        PlayEnemyDeath();
    }

    private void PlayOneShot(AudioClip clip, float scale = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, masterVolume * sfxVolume * scale);
    }

    private void RefreshMusicVolume()
    {
        if (musicSource != null)
            musicSource.volume = masterVolume * musicVolume;
    }

    private void BuildSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;

        GameObject sfxObj = new GameObject("SfxSource");
        sfxObj.transform.SetParent(transform, false);
        sfxSource = sfxObj.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
    }

    private void BuildClips()
    {
        menuMusic = ProceduralAudioGenerator.CreateMusicLoop("Music_Menu", 92f,
            new[] { 220f, 262f, 330f, 392f, 330f, 262f }, 110f, 16f, 0.22f);
        hubMusic = ProceduralAudioGenerator.CreateMusicLoop("Music_Hub", 84f,
            new[] { 196f, 247f, 294f, 330f, 294f, 247f }, 98f, 18f, 0.2f);
        dungeonMusic = ProceduralAudioGenerator.CreateMusicLoop("Music_Dungeon", 108f,
            new[] { 165f, 196f, 220f, 247f, 220f, 196f }, 82f, 16f, 0.21f);
        bossMusic = ProceduralAudioGenerator.CreateMusicLoop("Music_Boss", 128f,
            new[] { 147f, 175f, 220f, 262f, 220f, 175f }, 73f, 14f, 0.24f);

        uiClickClip = ProceduralAudioGenerator.CreateOneShot("Sfx_UiClick", 880f, 0.05f, 0.25f);
        playerHitClip = ProceduralAudioGenerator.CreateOneShot("Sfx_PlayerHit", 140f, 0.12f, 0.35f);
        enemyHitClip = ProceduralAudioGenerator.CreateOneShot("Sfx_EnemyHit", 320f, 0.07f, 0.28f);
        enemyDeathClip = ProceduralAudioGenerator.CreateNoiseBurst("Sfx_EnemyDeath", 0.18f, 0.22f);
        bossPhaseClip = ProceduralAudioGenerator.CreateOneShot("Sfx_BossPhase", 55f, 0.35f, 0.4f);
        quizCorrectClip = ProceduralAudioGenerator.CreateOneShot("Sfx_QuizCorrect", 660f, 0.14f, 0.3f);
        quizWrongClip = ProceduralAudioGenerator.CreateOneShot("Sfx_QuizWrong", 180f, 0.18f, 0.32f);
        roomClearClip = ProceduralAudioGenerator.CreateOneShot("Sfx_RoomClear", 523f, 0.22f, 0.28f, false);
        gunshotClip = ProceduralAudioGenerator.CreateGunshot("Sfx_Gunshot");
        meleeSwingClip = ProceduralAudioGenerator.CreateMeleeSwing("Sfx_MeleeSwing");
    }
}
