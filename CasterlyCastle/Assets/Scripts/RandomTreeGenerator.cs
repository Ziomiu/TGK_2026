using System.Collections.Generic;
using UnityEngine;

public class RandomTreeGenerator : MonoBehaviour
{
    [Header("Tree Prefabs")]
    public GameObject[] treePrefabs;

    [Header("Rectangle Area")]
    public Vector3 center = Vector3.zero;
    public float width = 40f;
    public float length = 30f;

    [Header("Tree Placement")]
    public int treeCount = 50;
    public float minimumDistance = 2.5f;
    public int maxPlacementAttempts = 1000;

    [Header("Random Look")]
    public Vector2 randomScale = new Vector2(0.9f, 1.2f);
    public bool randomRotation = true;

    [Header("Tree Collider")]
    public bool addCollider = true;
    public float colliderRadius = 0.35f;
    public float colliderHeight = 3f;
    public Vector3 colliderCenter = new Vector3(0f, 1.5f, 0f);

    [Header("Parent Object")]
    public Transform treesParent;

    [Header("Generation")]
    public bool generateOnStart = false;

    private readonly List<Vector3> placedPositions = new List<Vector3>();

    private void Start()
    {
        if (generateOnStart)
        {
            GenerateTrees();
        }
    }

    [ContextMenu("Generate Trees")]
    public void GenerateTrees()
    {
        if (treePrefabs == null || treePrefabs.Length == 0)
        {
            Debug.LogWarning("No tree prefabs assigned.");
            return;
        }

        ClearTrees();
        placedPositions.Clear();

        int placedTrees = 0;
        int attempts = 0;

        while (placedTrees < treeCount && attempts < maxPlacementAttempts)
        {
            attempts++;

            Vector3 randomPosition = GetRandomPositionInsideRectangle();

            if (!IsFarEnoughFromOtherTrees(randomPosition))
            {
                continue;
            }

            SpawnTree(randomPosition);
            placedPositions.Add(randomPosition);
            placedTrees++;
        }

        if (placedTrees < treeCount)
        {
            Debug.LogWarning(
                $"Only placed {placedTrees} out of {treeCount} trees. " +
                "Try lowering Minimum Distance, increasing the area size, or increasing Max Placement Attempts."
            );
        }
    }

    private Vector3 GetRandomPositionInsideRectangle()
    {
        float halfWidth = width / 2f;
        float halfLength = length / 2f;

        float randomX = Random.Range(-halfWidth, halfWidth);
        float randomZ = Random.Range(-halfLength, halfLength);

        return center + new Vector3(randomX, 0f, randomZ);
    }

    private bool IsFarEnoughFromOtherTrees(Vector3 position)
    {
        float minimumDistanceSquared = minimumDistance * minimumDistance;

        foreach (Vector3 placedPosition in placedPositions)
        {
            Vector3 flatDifference = new Vector3(
                position.x - placedPosition.x,
                0f,
                position.z - placedPosition.z
            );

            if (flatDifference.sqrMagnitude < minimumDistanceSquared)
            {
                return false;
            }
        }

        return true;
    }

    private void SpawnTree(Vector3 position)
    {
        GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];

        Quaternion rotation = Quaternion.identity;

        if (randomRotation)
        {
            rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        }

        GameObject tree = Instantiate(
            prefab,
            position,
            rotation,
            treesParent != null ? treesParent : transform
        );

        float scale = Random.Range(randomScale.x, randomScale.y);
        tree.transform.localScale *= scale;

        if (addCollider)
        {
            AddTreeCollider(tree);
        }
    }

    private void AddTreeCollider(GameObject tree)
    {
        CapsuleCollider capsuleCollider = tree.GetComponent<CapsuleCollider>();

        if (capsuleCollider == null)
        {
            capsuleCollider = tree.AddComponent<CapsuleCollider>();
        }

        capsuleCollider.radius = colliderRadius;
        capsuleCollider.height = colliderHeight;
        capsuleCollider.center = colliderCenter;
        capsuleCollider.isTrigger = false;
    }

    [ContextMenu("Clear Trees")]
    public void ClearTrees()
    {
        Transform parent = treesParent != null ? treesParent : transform;

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(parent.GetChild(i).gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, new Vector3(width, 0.1f, length));

        Gizmos.color = Color.yellow;

        foreach (Vector3 position in placedPositions)
        {
            Gizmos.DrawWireSphere(position, minimumDistance / 2f);
        }
    }
}