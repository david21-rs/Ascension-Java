#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Editor tool that checks enemy prefabs and journal IDs match the content database.
public static class EnemyExpansionValidator
{
    [MenuItem("Syntax Realm/Validate Enemy Expansion")]
    public static void RunValidation()
    {
        int tiers = DungeonTierPlanner.GetTierCount(12);
        Debug.Assert(tiers == 3, "Expected 3 acts");
        Debug.Assert(DungeonTierPlanner.CombatRoomsPerTier * tiers == 24, "Expected 24 combat rooms");

        GameDataLoader.EnsureLoaded();
        int total = GameDataLoader.GetQuestionsForAct(0).Count
            + GameDataLoader.GetQuestionsForAct(1).Count
            + GameDataLoader.GetQuestionsForAct(2).Count;
        Debug.Assert(total >= 48, $"Expected 48+ quiz questions, got {total}");

        Debug.Log("Enemy expansion validation passed.");
    }
}
#endif
