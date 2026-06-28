using System.Collections;
using UnityEngine;

public static class SyntaxRealmTestHelpers
{
    public static GameplayStateManager EnsureGameplayState()
    {
        if (GameplayStateManager.Instance != null)
            return GameplayStateManager.Instance;

        GameObject go = new GameObject("TestGameplayStateManager");
        return go.AddComponent<GameplayStateManager>();
    }

    public static AudioManager EnsureAudio()
    {
        if (AudioManager.Instance != null)
            return AudioManager.Instance;

        GameObject go = new GameObject("TestAudioManager");
        return go.AddComponent<AudioManager>();
    }

    public static GameObject SpawnEnemyPrefab(string id)
    {
        GameObject prefab = EnemyPrefabFactory.CreateEnemyPrefab(id);
        GameObject instance = Object.Instantiate(prefab);
        instance.SetActive(true);
        instance.transform.position = Vector3.zero;
        return instance;
    }

    public static GameObject SpawnBossPrefab(int actIndex)
    {
        GameObject prefab = EnemyPrefabFactory.GetBossPrefab(actIndex);
        GameObject instance = Object.Instantiate(prefab);
        instance.SetActive(true);
        instance.transform.position = Vector3.zero;
        return instance;
    }

    public static IEnumerator WaitFrames(int count)
    {
        for (int i = 0; i < count; i++)
            yield return null;
    }

    public static void PrepareDungeonRunState()
    {
        GameplayStateManager gsm = EnsureGameplayState();
        gsm.SetMainMenuActive(false);
        gsm.SetInHub(false);
        gsm.EndRunIntro();
        Time.timeScale = 1f;
    }

    public static void Cleanup(params Object[] objects)
    {
        foreach (Object obj in objects)
        {
            if (obj != null)
                Object.Destroy(obj);
        }
    }
}
