using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SignpostSpawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float spawnDistance = 3f;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnInteract);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnInteract);
    }

    private void OnInteract(SelectEnterEventArgs args)
    {
        SpawnObject();
    }

    public void SpawnObject()
    {
        Vector3 spawnPosition = transform.position + transform.forward * spawnDistance;
        Quaternion rotation = transform.rotation * Quaternion.Euler(-89.98f, 180f, 0f);

        Instantiate(objectToSpawn, spawnPosition, rotation);
    }
}