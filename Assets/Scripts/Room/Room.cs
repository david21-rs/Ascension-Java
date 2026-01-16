using UnityEngine;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    [Header("Room Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private int minEnemies = 3;
    [SerializeField] private int maxEnemies = 6;
    [SerializeField] private float spawnRadius = 8f;
    
    [Header("Doors")]
    [SerializeField] private GameObject[] doors; 
    
    [Header("Spawn Points")]
    [SerializeField] private Transform[] enemySpawnPoints; 
    
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool roomCleared = false;
    private bool roomStarted = false;

    // This lets the door script check if the room is done
    public bool IsRoomCleared => roomCleared;

    public void StartRoom()
    {
        if (roomStarted) return;
        
        roomStarted = true;
        CloseDoors();
        SpawnEnemies();
    }

    void Update()
    {
        if (!roomCleared && roomStarted)
        {
            activeEnemies.RemoveAll(enemy => enemy == null);
            
            if (activeEnemies.Count == 0)
            {
                OnRoomCleared();
            }
        }
    }

    private void SpawnEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("No enemies assigned to this room. Auto-clearing.");
            roomCleared = true; 
            return;
        }

        int enemyCount = Random.Range(minEnemies, maxEnemies + 1);
        
        for (int i = 0; i < enemyCount; i++)
        {
            // Pick a random prefab
            GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

            if (enemyPrefab == null)
            {
                Debug.LogError("CRITICAL: One of the slots in 'Enemy Prefabs' is empty! skipping...");
                continue;
            }

            Vector3 spawnPos;
            
            if (enemySpawnPoints != null && enemySpawnPoints.Length > 0)
            {
                Transform spawnPoint = enemySpawnPoints[Random.Range(0, enemySpawnPoints.Length)];
                spawnPos = spawnPoint.position;
            }
            else
            {
                Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
                spawnPos = transform.position + new Vector3(randomCircle.x, 1, randomCircle.y);
            }
            
            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, transform);
            activeEnemies.Add(enemy);
        }
    }

    private void OnRoomCleared()
    {
        roomCleared = true;
        OpenDoors();
        Debug.Log("Room cleared!");
    }

    private void CloseDoors()
    {
        foreach (GameObject door in doors)
        {
            if (door != null) door.SetActive(true);
        }
    }

    private void OpenDoors()
    {
        foreach (GameObject door in doors)
        {
            if (door != null) door.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}