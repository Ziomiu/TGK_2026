using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int totalEnemyCountToSpawn = 100; // Total pool size for this wave
    [SerializeField] private int maxActiveEnemies = 10;       // The strict cap on the field

    [Header("Targets")]
    [SerializeField] private Transform intermediateTarget;
    [SerializeField] private Transform defaultTarget;
    [SerializeField] private Transform player;

    [Header("Spawn Area")]
    [SerializeField] private Vector3 areaCenter = new Vector3(0f, 0.5f, 15f);
    [SerializeField] private Vector3 areaSize = new Vector3(20f, 1f, 10f);

    [Header("NavMesh")]
    [SerializeField] private float navMeshSearchRadius = 3f;

    [Header("Spacing")]
    [SerializeField] private float minDistanceBetweenEnemies = 2f;
    [SerializeField] private int maxPlacementAttemptsPerEnemy = 30;

    [Header("Timing")]
    [SerializeField] private float spawnDelay = 1.5f;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool allEnemiesSpawned = false;

    private void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    private void Update()
    {
        // Only start checking for the win state after the spawner finishes its job
        if (allEnemiesSpawned)
        {
            CleanActiveEnemyList();

            // If there are no enemies left alive, trigger the win state!
            if (activeEnemies.Count == 0)
            {
                WinMatch();
            }
        }
    }

    private IEnumerator SpawnEnemies()
    {
        int spawnedTotal = 0;

        while (spawnedTotal < totalEnemyCountToSpawn)
        {
            CleanActiveEnemyList();

            if (activeEnemies.Count >= maxActiveEnemies)
            {
                yield return null; 
                continue;
            }

            bool placed = false;

            for (int attempt = 0; attempt < maxPlacementAttemptsPerEnemy; attempt++)
            {
                if (!TryGetRandomPositionOnNavMesh(out Vector3 pos))
                    continue;

                if (!IsFarEnough(pos))
                    continue;

                GameObject enemy = Instantiate(
                    enemyPrefab,
                    pos,
                    Quaternion.identity
                );

                SetupEnemy(enemy);

                activeEnemies.Add(enemy);
                spawnedTotal++;
                placed = true;
                break;
            }

            if (!placed)
            {
                yield return new WaitForSeconds(0.5f);
                continue;
            }

            yield return new WaitForSeconds(spawnDelay);
        }

        Debug.Log($"All {totalEnemyCountToSpawn} wave enemies have been processed.");
        
        // Tell the Update loop it's now okay to look for the final kill count
        allEnemiesSpawned = true; 
    }

    private void WinMatch()
    {
        // Disable this script so it stops tracking and running WinGame every single frame
        enabled = false; 

        GameManager gameManager = Object.FindFirstObjectByType<GameManager>();
        if (gameManager != null)
        {
            gameManager.WinGame(); // Assuming your GameManager script has a public WinGame method
        }
        else
        {
            Debug.LogError("Could not find GameManager in the scene to call WinGame()!");
        }
    }

    private void SetupEnemy(GameObject enemy)
    {
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.intermediateTarget = intermediateTarget;
            movement.defaultTarget = defaultTarget;
            movement.player = player;
        }
    }

    private bool TryGetRandomPositionOnNavMesh(out Vector3 result)
    {
        Vector3 randomPosition = GetRandomPositionInArea();

        if (NavMesh.SamplePosition(
            randomPosition,
            out NavMeshHit hit,
            navMeshSearchRadius,
            NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    private Vector3 GetRandomPositionInArea()
    {
        float x = Random.Range(areaCenter.x - areaSize.x * 0.5f, areaCenter.x + areaSize.x * 0.5f);
        float z = Random.Range(areaCenter.z - areaSize.z * 0.5f, areaCenter.z + areaSize.z * 0.5f);

        return new Vector3(x, areaCenter.y, z);
    }

    private bool IsFarEnough(Vector3 candidate)
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
            {
                if (Vector3.Distance(candidate, enemy.transform.position) < minDistanceBetweenEnemies)
                    return false;
            }
        }

        return true;
    }

    private void CleanActiveEnemyList()
    {
        activeEnemies.RemoveAll(item => item == null);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}