using UnityEngine;
[RequireComponent(typeof(Renderer))]
public class getBounds : MonoBehaviour
{
    public GameObject prefab;
    public bool spawnPrefab;
    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        Bounds bounds = rend.bounds;
        Vector3 extents = bounds.extents;
        if (rend != null)
        {
            Vector3 size = rend.bounds.size;
            Vector3 center = rend.bounds.center;
            Vector3 min = rend.bounds.min;
            Vector3 max = rend.bounds.max;
            Debug.Log($"Object '{gameObject.name}' size: {size}");
            Debug.Log($"center: {center}");
            Debug.Log($"min: {min}");
            Debug.Log($"max: {max}");

            // If option to spawn a prefab is chosen
            // spawn a prefab at the (center height) edge of the wall 
            if (spawnPrefab)
            {

                string largerDimension = null;
                if (size.x >= size.z) { largerDimension = "x"; }
                else if (size.x <= size.z) { largerDimension = "z"; }
                else { Debug.Log("couldn't measure dimensions properly"); }


                Vector3 spawnPosition = center;

                spawnPosition.x += extents.x;
                spawnPosition.z += extents.z;

                //if (largerDimension == "x")
                //{
                //    spawnPosition.x = max.x;
                //}
                //else if (largerDimension == "z")
                //{
                //    spawnPosition.z = max.z;
                //}
                //else
                //{
                //    Debug.Log("couldn't measure dimensions properly");
                //}

                //Vector3 tempPosition = center;
                Debug.Log($"Spawning at location: {spawnPosition}");
                Instantiate(prefab, spawnPosition, Quaternion.identity);
            }
        }
        else
        {
            Debug.LogWarning($"Object '{gameObject.name}' has no Renderer component.");
        }
    }
}