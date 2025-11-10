using UnityEngine;


[RequireComponent(typeof(Renderer))]
public class SpawnCenter : MonoBehaviour
{
    public GameObject prefabToSpawn;

    void Start()
    {
        if (prefabToSpawn == null)
        {
            Debug.LogWarning("No prefab assigned.");
            return;
        }

        Renderer rend = GetComponent<Renderer>();
        if (rend == null)
        {
            Debug.LogWarning("No Renderer found.");
            return;
        }

        Vector3 center = rend.bounds.center;
        Vector3 size = rend.bounds.size;

        // Offset forward so it sits on the surface of the wall
        Vector3 spawnPosition = new Vector3(
            center.x,
            center.y,
            rend.bounds.max.z + 0.01f // 1 cm in front of wall
        );

        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        Debug.Log($"Spawned prefab at center of wall '{gameObject.name}': {spawnPosition}");
    }
}