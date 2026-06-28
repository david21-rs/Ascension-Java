using System.Collections.Generic;
using NUnit.Framework;

public class JavaMinigameLibraryTests
{
    [Test]
    public void AllChallenges_HaveUniqueIds()
    {
        var ids = new HashSet<string>();
        foreach (JavaMinigameChallenge c in JavaMinigameLibrary.All)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(c.id), "Challenge missing id");
            Assert.IsTrue(ids.Add(c.id), $"Duplicate minigame id: {c.id}");
        }

        Assert.Greater(JavaMinigameLibrary.All.Length, 10, "Expected a sizable minigame library");
    }

    [Test]
    public void GetById_ReturnsMatchingChallenge()
    {
        JavaMinigameChallenge first = JavaMinigameLibrary.All[0];
        Assert.AreSame(first, JavaMinigameLibrary.GetById(first.id));
    }

    [Test]
    public void GetById_ReturnsNull_ForUnknownId()
    {
        Assert.IsNull(JavaMinigameLibrary.GetById("does_not_exist_xyz"));
    }

    [Test]
    public void EveryChallenge_HasValidAnswers()
    {
        foreach (JavaMinigameChallenge c in JavaMinigameLibrary.All)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(c.question), $"{c.id} missing question");
            Assert.IsNotNull(c.options, $"{c.id} options null");
            Assert.GreaterOrEqual(c.options.Length, 2, $"{c.id} needs options");
            Assert.GreaterOrEqual(c.correctIndex, 0, $"{c.id} correctIndex invalid");
            Assert.Less(c.correctIndex, c.options.Length, $"{c.id} correctIndex out of range");
        }
    }
}
