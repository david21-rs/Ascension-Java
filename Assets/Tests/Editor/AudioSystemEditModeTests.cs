using NUnit.Framework;
using UnityEngine;

public class AudioSystemEditModeTests
{
    [Test]
    public void ProceduralAudioGenerator_CreatesNonNullClips()
    {
        AudioClip loop = ProceduralAudioGenerator.CreateLoop("TestLoop", new[] { 220f }, 0.25f);
        AudioClip shot = ProceduralAudioGenerator.CreateOneShot("TestShot", 440f, 0.05f);
        AudioClip noise = ProceduralAudioGenerator.CreateNoiseBurst("TestNoise", 0.05f);

        Assert.IsNotNull(loop);
        Assert.IsNotNull(shot);
        Assert.IsNotNull(noise);
        Assert.Greater(loop.samples, 0);
        Assert.Greater(shot.samples, 0);
        Assert.Greater(noise.samples, 0);

        Object.DestroyImmediate(loop);
        Object.DestroyImmediate(shot);
        Object.DestroyImmediate(noise);
    }

    [Test]
    public void UIStyle_GetWhiteSprite_IsUsable()
    {
        Sprite sprite = UIStyle.GetWhiteSprite();
        Assert.IsNotNull(sprite);
        Assert.Greater(sprite.texture.width, 0);
    }
}
