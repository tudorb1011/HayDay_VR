using UnityEngine;

public class PlotAutoSpawn : MonoBehaviour
{
    public Transform spawnPoint;
    private bool isPlanted = false;
    private PlayerScript player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.GetComponent<PlayerScript>();
    }

    public void PlantSeed()
    {
        if (isPlanted || player == null) return;

        Seed selectedSeed = player.GetCurrentSeed();
        if (selectedSeed == null) return;

        if (player.SpendMoney(selectedSeed.cost))
        {
            Instantiate(selectedSeed.seedPrefab, spawnPoint.position, spawnPoint.rotation, transform);
            isPlanted = true;
            Debug.Log("Planted " + selectedSeed.seedName);
        }
        else
        {
            Debug.Log("Not enough money!");
        }
    }

    public void ResetPlot()
    {
        isPlanted = false;
    }
}
