using UnityEngine;

public class ChickenWander : MonoBehaviour
{
    public float moveSpeed = 0.4f;
    public float wanderRadius = 2f;

    public float idleTiltAngle = 45f; // tilt down angle
    public float tiltSpeed = 4f;      // tilt speed
    public float idleWaitTime = 0.1f; // wait after last tilt up
    public int maxPecks = 5;          // maximum number of pecks

    [Header("Egg Settings")]
    public GameObject eggPrefab;      // egg to spawn
    [Range(0f, 1f)]
    public float eggChance = 0.2f;    // 20% chance to spawn an egg

    private Vector3 spawnPoint;
    private Vector3 targetPoint;

    private bool moving = false;
    private float waitTimer = 0f;

    private enum IdlePhase { None, TiltDown, TiltUp, Wait }
    private IdlePhase idlePhase = IdlePhase.None;
    private int peckCount = 0;
    private int currentPeck = 0;

    void Start()
    {
        spawnPoint = transform.position;
        PickNewTarget();
    }

    void Update()
    {
        if (moving)
        {
            MoveTowardsTarget();
        }
        else
        {
            HandleIdle();
        }
    }

    void MoveTowardsTarget()
    {
        Vector3 direction = (targetPoint - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        // Rotate to face movement
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 0.1f);

        // Check if reached target
        if (Vector3.Distance(transform.position, targetPoint) < 0.5f)
        {
            moving = false;

            // Randomize peck count for this idle
            peckCount = Random.Range(0, maxPecks + 1);
            currentPeck = 0;

            idlePhase = (peckCount > 0) ? IdlePhase.TiltDown : IdlePhase.Wait;

            // Set wait timer if no pecks
            if (peckCount == 0)
                waitTimer = idleWaitTime;
        }
    }

    void HandleIdle()
    {
        switch (idlePhase)
        {
            case IdlePhase.TiltDown:
                {
                    Quaternion targetRotation = Quaternion.Euler(idleTiltAngle, transform.eulerAngles.y, transform.eulerAngles.z);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * tiltSpeed);

                    if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
                        idlePhase = IdlePhase.TiltUp;
                    break;
                }

            case IdlePhase.TiltUp:
                {
                    Quaternion upright = Quaternion.Euler(0f, transform.eulerAngles.y, transform.eulerAngles.z);
                    transform.rotation = Quaternion.Slerp(transform.rotation, upright, Time.deltaTime * tiltSpeed);

                    if (Quaternion.Angle(transform.rotation, upright) < 1f)
                    {
                        currentPeck++;
                        if (currentPeck < peckCount)
                        {
                            idlePhase = IdlePhase.TiltDown;
                        }
                        else
                        {
                            // After last tilt-up, maybe spawn an egg
                            TrySpawnEgg();

                            idlePhase = IdlePhase.Wait;
                            waitTimer = idleWaitTime;
                        }
                    }
                    break;
                }

            case IdlePhase.Wait:
                {
                    waitTimer -= Time.deltaTime;
                    if (waitTimer <= 0f)
                    {
                        PickNewTarget();
                        idlePhase = IdlePhase.None;
                    }
                    break;
                }

            case IdlePhase.None:
                break;
        }
    }

    void TrySpawnEgg()
{
    if (eggPrefab != null && Random.value < eggChance)
    {
        // Spawn the egg slightly above the chicken (e.g., 0.5 units)
        Vector3 spawnPos = transform.position + Vector3.up * 0.1f;
        Instantiate(eggPrefab, spawnPos, Quaternion.identity);
    }
}

    void PickNewTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
        targetPoint = spawnPoint + new Vector3(randomCircle.x, 0f, randomCircle.y);
        moving = true;
    }
}