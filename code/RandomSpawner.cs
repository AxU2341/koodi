using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject prefabToSpawn;

    [Header("asetukset")]
    public int spawnCount = 10;

    [Tooltip("min distance (XYZ)")]
    public Vector3 minDistance = new Vector3(1f, 0f, 1f);

    [Tooltip("max distance (XYZ)")]
    public Vector3 maxDistance = new Vector3(5f, 0f, 5f);

    [Header("koko")]
    public Vector3 minScale = Vector3.one * 0.5f;
    public Vector3 maxScale = Vector3.one * 2f;

    [Header("väri")]
    public bool useRandomColor = true;
    public Color[] possibleColors;

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 offset = new Vector3(
                RandomOffset(minDistance.x, maxDistance.x),
                RandomOffset(minDistance.y, maxDistance.y),
                RandomOffset(minDistance.z, maxDistance.z)
            );

            Vector3 spawnPos = transform.position + offset;

            GameObject obj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

            
            obj.transform.localScale = new Vector3(
                Random.Range(minScale.x, maxScale.x),
                Random.Range(minScale.y, maxScale.y),
                Random.Range(minScale.z, maxScale.z)
            );

            // Random color
            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null)
            {
                if (useRandomColor)
                    rend.material.color = Random.ColorHSV();
                else if (possibleColors.Length > 0)
                    rend.material.color = possibleColors[Random.Range(0, possibleColors.Length)];
            }
        }
    }

    float RandomOffset(float min, float max)
    {
        float sign = Random.value < 0.5f ? -1f : 1f;
        return sign * Random.Range(min, max);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, maxDistance * 2f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, minDistance * 2f);
    }
}
