using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 velocity;
    Transform worldCenter;
    [SerializeField] EnemyStats enemyStats;

    private Vector3 hitNormal;

    Transform playerTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        worldCenter = GameObject.FindGameObjectWithTag("WorldCentre").transform;
    }

    public void Spawn(Vector3 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Quaternion finalRotation = rb.rotation;

        Vector3 dirToCenter = transform.position - worldCenter.position;

        if (SurfaceStick.TryGetSurface(transform.position, dirToCenter, out RaycastHit hit, 20))
        {
            // Rotate to be parrelel to surface
            Quaternion targetRotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
            finalRotation = targetRotation;

            hitNormal = hit.normal;
        }

        // Move player based on input
        MoveEnemy(finalRotation);
    }

    void MoveEnemy(Quaternion finalRotation)
    {
        Vector3 distance = transform.position - playerTransform.position;

        float magnitude = distance.sqrMagnitude;

        if (enemyStats.minDistance < magnitude && magnitude < enemyStats.maxDistance)
        {
            Vector3 finalPosition = rb.position;
            Vector3 forwardMovement = playerTransform.position - transform.position;
            finalPosition += forwardMovement * Time.fixedDeltaTime;

            finalRotation *= Quaternion.Euler(0f, 0f, 0f);

            rb.MovePosition(finalPosition);
            rb.MoveRotation(finalRotation);
        }
        
    }

}
