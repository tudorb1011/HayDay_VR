using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public int width = 10;
    public int height = 10;

    public GameObject tilePrefab;

    private Vector3 tileSize;

    void Start()
    {
        GetTileSize();
        GenerateMap();
    }

    void GetTileSize()
    {
        Renderer renderer = tilePrefab.GetComponent<Renderer>();

        if (renderer != null)
        {
            tileSize = renderer.bounds.size;
        }
        else
        {
            tileSize = Vector3.one; // fallback
            Debug.LogWarning("Tile prefab has no Renderer. Using size 1.");
        }
    }

    void GenerateMap()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 position = new Vector3(
                    x * tileSize.x / 2,
                    0,
                    z * tileSize.z / 2
                );

                Instantiate(tilePrefab, position, Quaternion.identity, transform);
            }
        }
    }
}