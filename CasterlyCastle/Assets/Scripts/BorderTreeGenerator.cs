using UnityEngine;

public class BorderTreeGenerator : MonoBehaviour
{
    [Header("Tree Prefabs")]
    public GameObject[] treePrefabs;

    [Header("Rectangle Area")]
    public Vector3 center = Vector3.zero;
    public float width = 40f;
    public float length = 30f;

    [Header("Tree Placement")]
    public float spacing = 2f;
    public float randomOffset = 0.2f;
    public Vector2 randomScale = new Vector2(0.9f, 1.2f);
    public bool generateOnStart = false;

    [Header("Tree Collider")]
    public bool addCollider = true;
    public float colliderRadius = 0.35f;
    public float colliderHeight = 3f;
    public Vector3 colliderCenter = new Vector3(0f, 1.5f, 0f);

    [Header("Parent Object")]
    public Transform treesParent;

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

        float halfWidth = width / 2f;
        float halfLength = length / 2f;

        // Front and back edges
        for (float x = -halfWidth; x <= halfWidth; x += spacing)
        {
            SpawnTree(center + new Vector3(x, 0f, -halfLength));
            SpawnTree(center + new Vector3(x, 0f, halfLength));
        }

        // Left and right edges
        for (float z = -halfLength + spacing; z <= halfLength - spacing; z += spacing)
        {
            SpawnTree(center + new Vector3(-halfWidth, 0f, z));
            SpawnTree(center + new Vector3(halfWidth, 0f, z));
        }
    }

    private void SpawnTree(Vector3 position)
    {
        GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];

        Vector3 randomPositionOffset = new Vector3(
            Random.Range(-randomOffset, randomOffset),
            0f,
            Random.Range(-randomOffset, randomOffset)
        );

        Quaternion randomRotation = Quaternion.Euler(
            0f,
            Random.Range(0f, 360f),
            0f
        );

        GameObject tree = Instantiate(
            prefab,
            position + randomPositionOffset,
            randomRotation,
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
    }
}