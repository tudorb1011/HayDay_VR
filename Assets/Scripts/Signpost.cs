using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SignpostSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject objectToSpawn;
    public float spawnDistance = 3f;

    [Header("Cost")]
    public int spawnCost = 10;

    [Header("Player")]
    public PlayerScript player;

    [Header("Hover Text")]
    public GameObject hoverText;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;

    // Prevents double spawning / double money spending
    private bool hasSpawned = false;

    private void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

        // Make sure text starts hidden
        if (hoverText != null)
            hoverText.SetActive(false);
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnInteract);

        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnInteract);

        interactable.hoverEntered.RemoveListener(OnHoverEnter);
        interactable.hoverExited.RemoveListener(OnHoverExit);
    }

    private void OnInteract(SelectEnterEventArgs args)
    {
        SpawnObject();
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        EnableText();
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        DisableText();
    }

    public void SpawnObject()
    {
        // Prevent running twice
        if (hasSpawned)
            return;

        hasSpawned = true;

        // Check if player exists
        if (player == null)
        {
            Debug.LogWarning("Player reference missing!");
            hasSpawned = false;
            return;
        }

        // Spend money first
        if (!player.SpendMoney(spawnCost))
        {
            Debug.Log("Not enough money to spawn object!");
            hasSpawned = false;
            return;
        }

        // Spawn object
        Vector3 spawnPosition = transform.position + transform.forward * spawnDistance;
        Quaternion rotation = transform.rotation * Quaternion.Euler(-89.98f, 0f, 0f);

        Instantiate(objectToSpawn, spawnPosition, rotation);

        // Destroy this signpost after spawning
        Destroy(gameObject);
    }

    public void EnableText()
    {
        if (hoverText != null)
            hoverText.SetActive(true);
    }

    public void DisableText()
    {
        if (hoverText != null)
            hoverText.SetActive(false);
    }
}