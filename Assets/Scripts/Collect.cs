using UnityEngine;

public class Collect : MonoBehaviour
{
    public int sellValue = 10;

    public void CollectCrop()
    {
        if (CartBehaviour.Instance == null)
        {
            Debug.LogError("No Cart found in scene!");
            return;
        }

        Debug.Log("Sending " + sellValue + " to CART");

        CartBehaviour.Instance.AddToCart(sellValue);

        Destroy(gameObject);
    }
}