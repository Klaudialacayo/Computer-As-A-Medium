using UnityEngine;

public class HotCocoaSpawner : MonoBehaviour
{
    public GameObject hotCocoaHealthPackPrefab;
    public Transform[] spawnPoints;

    private void Start()
    {
        if (hotCocoaHealthPackPrefab == null)
        {
            Debug.LogWarning("Drag the hot cocoa prefab into the spawner.", this);
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Add the three hot cocoa spawn points.", this);
            return;
        }

        int index = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[index];

        if (spawnPoint == null)
        {
            Debug.LogWarning("One of the hot cocoa spawn point slots is empty.", this);
            return;
        }

        Instantiate(hotCocoaHealthPackPrefab, spawnPoint.position, Quaternion.identity);
    }
}
