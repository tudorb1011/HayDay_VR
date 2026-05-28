using UnityEngine;

public class WaterDroplet : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlotAutoSpawn plot = other.GetComponentInParent<PlotAutoSpawn>();

        if (plot != null)
        {
            plot.ResetPlot();
            Destroy(gameObject);
        }
    }
}