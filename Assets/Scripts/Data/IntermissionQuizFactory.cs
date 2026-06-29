// Assembles multi-question act quizzes from the JSON question bank.
using System.Collections.Generic;
using UnityEngine;

public static class IntermissionQuizFactory
{
    public static QuizData BuildActQuiz(DungeonTierPlan tier, int actIndex, bool afterIntro, System.Random rng)
    {
        GameDataLoader.EnsureLoaded();
        List<QuizQuestionData> pool = GameDataLoader.GetQuestionsForAct(actIndex);
        if (pool.Count == 0)
            return BuildFallbackQuiz(tier, actIndex, afterIntro);

        var selected = new List<QuizQuestionData>();
        var indices = new List<int>();
        for (int i = 0; i < pool.Count; i++) indices.Add(i);
        Shuffle(indices, rng);

        for (int i = 0; i < indices.Count && selected.Count < 3; i++)
            selected.Add(pool[indices[i]]);

        while (selected.Count < 3)
        {
            Debug.LogWarning("IntermissionQuizFactory: question bank too small; repeating questions.");
            selected.Add(pool[rng.Next(pool.Count)]);
        }

        QuizData quiz = ScriptableObject.CreateInstance<QuizData>();
        quiz.quizId = afterIntro ? $"quiz_act{actIndex + 1}_intro" : $"quiz_act{actIndex + 1}_mix";
        quiz.speakerName = "Barbara Liskov";
        quiz.speakerColor = new Color(0.85f, 0.65f, 1f);
        quiz.question = selected[0].question;
        quiz.options = selected[0].GetOptions();
        quiz.correctIndex = selected[0].correctIndex;
        quiz.correctFeedback = "Correct.";
        quiz.wrongFeedback = "Not quite. Check your journal entries.";
        quiz.rewardDescription = "3/3: random reward | 2/3: fragments | 1/3: none";

        QuizManager.Instance?.RegisterQuizSession(quiz.quizId, selected.ToArray());
        return quiz;
    }

    private static QuizData BuildFallbackQuiz(DungeonTierPlan tier, int actIndex, bool afterIntro)
    {
        GameDatabase db = GameContentFactory.CreateDefaultDatabase();
        if (tier.quizIds == null || tier.quizIds.Length == 0) return null;
        QuizData source = db.GetQuiz(tier.quizIds[0]);
        if (source == null) return null;

        QuizData quiz = ScriptableObject.CreateInstance<QuizData>();
        quiz.quizId = afterIntro ? $"quiz_act{actIndex + 1}_intro" : $"quiz_act{actIndex + 1}_mix";
        quiz.speakerName = source.speakerName;
        quiz.speakerColor = source.speakerColor;
        quiz.question = source.question;
        quiz.options = source.options;
        quiz.correctIndex = source.correctIndex;
        quiz.correctFeedback = source.correctFeedback;
        quiz.wrongFeedback = source.wrongFeedback;
        quiz.rewardDescription = source.rewardDescription;
        return quiz;
    }

    private static void Shuffle(List<int> list, System.Random rng)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}

// Runtime quiz session state (lives in QuizManager, not on the ScriptableObject).
public class QuizSessionState
{
    public QuizQuestionData[] questions;
    public int currentIndex;
    public int correctCount;
}
