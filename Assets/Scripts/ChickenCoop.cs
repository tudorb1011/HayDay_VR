using UnityEngine;

public class ChickenCoop : MonoBehaviour
{
    [Header("Chicken Settings")]
    public GameObject chickenPrefab; // prefab with ChickenWander script
    public int chickenCount = 3;
    public float spawnRadius = 2f; // how far from the coop they spawn

    [Header("Safe Zone")]
    public float safeRadius = 1f; // don't spawn inside this radius around coop

    void Start()
    {
        SpawnChickens();
    }

    void SpawnChickens()
    {
        for (int i = 0; i < chickenCount; i++)
        {
            // Random angle around coop
            float angle = Random.Range(0f, 360f);
            float distance = Random.Range(safeRadius, spawnRadius);

            Vector3 offset = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * distance,
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad) * distance
            );

            Vector3 spawnPos = transform.position + offset;

            Instantiate(chickenPrefab, spawnPos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        }
    }
}