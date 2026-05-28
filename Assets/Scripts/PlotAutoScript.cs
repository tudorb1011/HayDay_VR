using UnityEngine;

public class PlotAutoSpawn : MonoBehaviour
{
    public Transform spawnPoint;

    [Header("Plot Colors")]
    public Color unplantedColor = new Color(0.45f, 0.45f, 0.45f);
    public Color plantedColor = Color.white;

    private bool isPlanted = false;

    private PlayerScript player;
    private Renderer rend;

    void Start()
    {
        // Find player
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
            player = p.GetComponent<PlayerScript>();

        // Get renderer from this object or children
        rend = GetComponentInChildren<Renderer>();

        ApplyColor();
    }

    void Update()
    {
        ApplyColor();
    }

    void ApplyColor()
    {
        if (rend == null)
            return;

        // Dark when empty, bright when planted
        Color targetColor = isPlanted ? plantedColor : unplantedColor;

        // URP / Unity 6
        if (rend.material.HasProperty("_BaseColor"))
        {
            rend.material.SetColor("_BaseColor", targetColor);
        }

        // Standard shader fallback
        if (rend.material.HasProperty("_Color"))
        {
            rend.material.color = targetColor;
        }
    }

    public void PlantSeed()
    {
        if (isPlanted || player == null)
            return;

        Seed selectedSeed = player.GetCurrentSeed();

        if (selectedSeed == null)
            return;

        if (player.SpendMoney(selectedSeed.cost))
        {
            Instantiate(
                selectedSeed.seedPrefab,
                spawnPoint.position,
                spawnPoint.rotation,
                transform
            );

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