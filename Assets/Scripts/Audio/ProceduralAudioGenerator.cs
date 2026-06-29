// Builds simple sine-wave music and SFX clips at runtime.
using UnityEngine;

public static class ProceduralAudioGenerator
{
    private const int SampleRate = 44100;

    public static AudioClip CreateLoop(string clipName, float[] frequencies, float seconds, float volume = 0.18f)
    {
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * seconds));
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float sample = 0f;
            for (int f = 0; f < frequencies.Length; f++)
                sample += Mathf.Sin(Mathf.PI * 2f * frequencies[f] * t) * volume / frequencies.Length;
            samples[i] = Mathf.Clamp(sample, -0.95f, 0.95f);
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public static AudioClip CreateMusicLoop(string clipName, float bpm, float[] melodyNotes, float bassNote,
        float seconds, float volume = 0.2f)
    {
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * seconds));
        float[] samples = new float[sampleCount];
        float beatDuration = 60f / Mathf.Max(30f, bpm);
        int melodyIndex;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float beatPhase = (t % beatDuration) / beatDuration;
            melodyIndex = Mathf.FloorToInt(t / beatDuration) % melodyNotes.Length;

            float melodyFreq = melodyNotes[melodyIndex];
            float melodyEnv = Mathf.SmoothStep(1f, 0f, beatPhase);
            float melody = Mathf.Sin(Mathf.PI * 2f * melodyFreq * t) * melodyEnv * 0.55f;

            float bassEnv = beatPhase < 0.18f ? 1f : Mathf.Exp(-(beatPhase - 0.18f) * 8f);
            float bass = Mathf.Sin(Mathf.PI * 2f * bassNote * t) * bassEnv * 0.45f;
            float harmony = Mathf.Sin(Mathf.PI * 2f * bassNote * 1.5f * t) * bassEnv * 0.18f;

            int beatNumber = Mathf.FloorToInt(t / beatDuration);
            float hat = 0f;
            if (beatPhase < 0.04f && beatNumber % 2 == 0)
                hat = (Random.value * 2f - 1f) * (1f - beatPhase / 0.04f) * 0.12f;

            samples[i] = Mathf.Clamp((melody + bass + harmony + hat) * volume, -0.95f, 0.95f);
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public static AudioClip CreateOneShot(string clipName, float frequency, float seconds, float volume = 0.35f, bool decay = true)
    {
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * seconds));
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float envelope = decay ? 1f - (i / (float)sampleCount) : 1f;
            samples[i] = Mathf.Sin(Mathf.PI * 2f * frequency * t) * volume * envelope;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public static AudioClip CreateGunshot(string clipName, float volume = 0.42f)
    {
        int sampleCount = Mathf.RoundToInt(SampleRate * 0.12f);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float env = Mathf.Exp(-t * 42f);
            float pop = Mathf.Sin(Mathf.PI * 2f * 180f * t) * 0.35f;
            float crack = (Random.value * 2f - 1f) * 0.65f;
            samples[i] = (pop + crack) * env * volume;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public static AudioClip CreateMeleeSwing(string clipName, float volume = 0.34f)
    {
        int sampleCount = Mathf.RoundToInt(SampleRate * 0.16f);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float progress = i / (float)sampleCount;
            float env = 1f - progress;
            float freq = Mathf.Lerp(900f, 220f, progress);
            float tone = Mathf.Sin(Mathf.PI * 2f * freq * t) * 0.25f;
            float whoosh = (Random.value * 2f - 1f) * env * 0.55f;
            samples[i] = (tone + whoosh) * env * volume;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public static AudioClip CreateNoiseBurst(string clipName, float seconds, float volume = 0.25f)
    {
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * seconds));
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float envelope = 1f - (i / (float)sampleCount);
            samples[i] = Random.Range(-1f, 1f) * volume * envelope;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
