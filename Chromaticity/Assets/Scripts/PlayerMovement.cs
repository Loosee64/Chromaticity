using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 velocity;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float turnSpeed;

    [SerializeField] InputActionReference move;
    [SerializeField] float surfaceOffset;
    private Vector3 moveInput;
    private Vector3 hitNormal;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = move.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 finalPosition = rb.position;
        Quaternion finalRotation = rb.rotation;

        if (SurfaceStick.TryGetSurface(transform.position, transform.up, out RaycastHit hit))
        {
            // Stick position
            Vector3 targetPosition = hit.point + hit.normal * surfaceOffset;
            finalPosition = targetPosition;

            Quaternion targetRotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
            finalRotation = targetRotation;

            hitNormal = hit.normal;
        }

        // Move player based on input
        MovePlayer(finalPosition, finalRotation);
    }

    void MovePlayer(Vector3 finalPosition, Quaternion finalRotation)
    {
        Vector3 forwardMovement = transform.forward * moveInput.y * moveSpeed;
        Vector3 planarMovement = Vector3.ProjectOnPlane(forwardMovement, hitNormal);
        finalPosition += planarMovement * Time.fixedDeltaTime;

        finalRotation *= Quaternion.Euler(0f, moveInput.x * turnSpeed * Time.fixedDeltaTime, 0f);

        rb.MovePosition(finalPosition);
        rb.MoveRotation(finalRotation);
    }
}
