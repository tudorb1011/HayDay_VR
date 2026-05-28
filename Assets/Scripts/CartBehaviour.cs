using UnityEngine;
using System.Collections;

public class CartBehaviour : MonoBehaviour
{
    public static CartBehaviour Instance;

    [Header("Movement")]
    [SerializeField] private float targetY = 34f;
    [SerializeField] private float payoutY = 32f;
    [SerializeField] private float moveSpeed = 5f;

    [Header("Delay")]
    [SerializeField] private float waitAtTop = 1.5f;

    private bool isMoving = false;
    private bool hasPaid = false;

    private float startY;
    private int storedValue = 0;

    private PlayerScript player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        startY = transform.position.y;

        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerScript>();

        Debug.Log("Cart ACTIVE (Singleton): " + GetInstanceID());
    }
    public void AddToCart(int amount)
    {
        storedValue += amount;
        Debug.Log("Cart value: " + storedValue);
    }

    public void ActivateCart()
    {
        if (!isMoving)
            StartCoroutine(MoveCartRoutine());
    }

    private IEnumerator MoveCartRoutine()
    {
        isMoving = true;
        hasPaid = false;

        // ASCEND
        while (transform.position.y < targetY)
        {
            Vector3 pos = transform.position;

            pos.y = Mathf.MoveTowards(
                pos.y,
                targetY,
                moveSpeed * Time.deltaTime
            );

            transform.position = pos;

            // PAY ONCE
            if (!hasPaid && transform.position.y >= payoutY)
            {
                hasPaid = true;

                Debug.Log($"PAY TRIGGER | storedValue = {storedValue}");

                if (storedValue > 0 && player != null)
                {
                    player.AddMoney(storedValue);
                    Debug.Log($"PAID PLAYER: {storedValue}");
                    storedValue = 0;
                }
            }

            yield return null;
        }

        yield return new WaitForSeconds(waitAtTop);

        // DESCEND
        while (transform.position.y > startY)
        {
            Vector3 pos = transform.position;

            pos.y = Mathf.MoveTowards(
                pos.y,
                startY,
                moveSpeed * Time.deltaTime
            );

            transform.position = pos;

            yield return null;
        }

        isMoving = false;
    }
}