// Plans enemy mixes, codex unlocks, and quiz IDs per dungeon act.
using UnityEngine;

using System.Collections;



public enum RoomEncounterPhase

{

    Intro,

    Mix,

    Boss

}



public struct DungeonTierPlan

{

    public int tierIndex;

    public int[] enemyIndices;

    public string[] codexIds;

    public string[] quizIds;

}



public static class DungeonTierPlanner

{

    public const int EnemiesPerAct = EnemyConfig.EnemiesPerAct;

    public const int IntroRooms = 4;

    public const int MixRooms = 3;

    public const int BossRooms = 1;

    public const int CombatRoomsPerTier = IntroRooms + MixRooms + BossRooms;

    public const int QuizzesPerAct = 2;



    public static int GetTierCount(int enemyCount)

    {

        if (enemyCount <= 0) return 0;

        return Mathf.Max(1, Mathf.CeilToInt(enemyCount / (float)EnemiesPerAct));

    }



    public static DungeonTierPlan GetTierPlan(int tierIndex, GameObject[] enemyPrefabs)

    {

        int enemyCount = enemyPrefabs.Length;

        int[] indices = new int[EnemiesPerAct];

        string[] codex = new string[EnemiesPerAct];

        string[] quizzes = new string[EnemiesPerAct];



        for (int i = 0; i < EnemiesPerAct; i++)

        {

            int enemyIndex = (tierIndex * EnemiesPerAct + i) % enemyCount;

            indices[i] = enemyIndex;

            GameObject prefab = enemyPrefabs[enemyIndex];

            codex[i] = EnemyRegistry.GetJournalId(prefab) ?? CodexManager.GetCodexIdForPrefab(prefab);

            quizzes[i] = EnemyRegistry.GetQuizIdForCodex(codex[i]);

        }



        return new DungeonTierPlan

        {

            tierIndex = tierIndex,

            enemyIndices = indices,

            codexIds = codex,

            quizIds = quizzes

        };

    }



    public static RoomEncounterPhase GetPhase(int roomInTier)

    {

        if (roomInTier < IntroRooms) return RoomEncounterPhase.Intro;

        if (roomInTier < IntroRooms + MixRooms) return RoomEncounterPhase.Mix;

        return RoomEncounterPhase.Boss;

    }



    public static int GetIntroSlot(int roomInTier) => roomInTier;



    public static bool ShouldInsertQuizAfterRoom(int roomInTier)

    {

        return roomInTier == IntroRooms - 1 || roomInTier == IntroRooms + MixRooms - 1;

    }



    public static string GetQuizSlotId(int tierIndex, int roomInTier)

    {

        if (roomInTier == IntroRooms - 1) return $"quiz_act{tierIndex + 1}_intro";

        if (roomInTier == IntroRooms + MixRooms - 1) return $"quiz_act{tierIndex + 1}_mix";

        return null;

    }

}

