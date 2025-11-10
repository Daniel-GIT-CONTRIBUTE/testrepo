using UnityEngine;
using System.Collections;

public class PrefabSpawner : MonoBehaviour
{
    public GameObject placeholderPrefab;   
    public GameObject toSpawnPrefab;  

    private GameObject placeholderInstance;

    public void SpawnAtAnchor(Vector3 anchorPosition)
    {        
        StartCoroutine(SpawnInteractableAfterDelay(0.5f));  // Wait 0.5 seconds
    }

    private IEnumerator SpawnInteractableAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        GameObject interactableInstance = Instantiate(toSpawnPrefab, placeholderInstance.transform.position, placeholderInstance.transform.rotation);
        interactableInstance.transform.SetParent(placeholderInstance.transform);
        // hide the placeholder
        placeholderInstance.SetActive(false);
    }
}
