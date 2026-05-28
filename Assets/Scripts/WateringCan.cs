using UnityEngine;

public class WaterDropletSpawner : MonoBehaviour
{
    [Header("Droplet Settings")]
    [SerializeField] private GameObject dropletPrefab;

    [Tooltip("How many droplets spawn per second")]
    [SerializeField] private float spawnRate = 20f;

    [Tooltip("Optional spawn point. If empty, this object's transform is used.")]
    [SerializeField] private Transform spawnPoint;

    [Header("Controls")]
    [SerializeField] private bool spawnOnStart = true;

    private float timer;
    private bool isSpawning;

    private void Start()
    {
        isSpawning = spawnOnStart;
    }

    private void Update()
    {
        if (!isSpawning || dropletPrefab == null)
            return;

        timer += Time.deltaTime;

        float interval = 1f / spawnRate;

        while (timer >= interval)
        {
            SpawnDroplet();
            timer -= interval;
        }
    }

    private void SpawnDroplet()
    {
        Transform point = spawnPoint != null ? spawnPoint : transform;

        Instantiate(
            dropletPrefab,
            point.position,
            point.rotation
        );
    }

    public void StartSpawning()
    {
        isSpawning = true;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void ToggleSpawning()
    {
        isSpawning = !isSpawning;
    }
}