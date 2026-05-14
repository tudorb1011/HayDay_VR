using UnityEngine;

public class PlotScript : MonoBehaviour
{
    public Transform spawnPoint;     // Where the seed will appear
    public GameObject seedPrefab;    // The seed prefab to plant

    private bool playerInRange = false;
    private bool isPlanted = false;

    public KeyCode interactKey = KeyCode.E;

    void Update()
    {
        if (playerInRange && !isPlanted && Input.GetKeyDown(interactKey))
        {
            PlantSeed();
        }
    }

    void PlantSeed()
    {
        if (seedPrefab != null)
        {
            Instantiate(seedPrefab, spawnPoint.position, spawnPoint.rotation, transform);
            isPlanted = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    // Optional: reset the plot after harvesting
    public void ResetPlot()
    {
        isPlanted = false;
    }
}