using UnityEngine;

public class Growth : MonoBehaviour
{
    [Header("Next Stage Settings")]
    public GameObject nextStage;        // Prefab for the next growth stage
    public float growTime = 3f;         // Time until growth
    public Vector3 rotationOffset;      // Rotation offset to apply on spawn (e.g., -90,0,0)

    void Start()
    {
        Invoke(nameof(Grow), growTime);
    }

    void Grow()
    {
        if (nextStage != null)
        {
            // Combine current rotation with rotationOffset
            Quaternion newRotation = transform.rotation * Quaternion.Euler(rotationOffset);

            // Spawn the next stage as a child of the same parent
            Instantiate(nextStage, transform.position, newRotation, transform.parent);
        }

        Destroy(gameObject);
    }
}