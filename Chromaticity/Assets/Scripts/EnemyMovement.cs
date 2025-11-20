using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 velocity;
    [SerializeField] private float speed;

    private Vector3 hitNormal;

    [SerializeField] Transform playerTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        SurfaceStick.GetNormalAndPlace(transform, out hitNormal);
        SurfaceStick.RotateToSurface(transform, hitNormal);
        MoveEnemy();
    }

    void MoveEnemy()
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction = Vector3.Normalize(direction);

        velocity.x = direction.x * speed;
        velocity.y = direction.y * speed;
        velocity.z = direction.z * speed;

        Debug.Log(direction);

        velocity = transform.TransformDirection(velocity); // Look into

        Vector3 projectedVelocity = Vector3.ProjectOnPlane(velocity, hitNormal.normalized);

        rb.AddForce(projectedVelocity, ForceMode.VelocityChange);
    }

}
