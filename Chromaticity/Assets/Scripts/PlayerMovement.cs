using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] Transform worldCenter;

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
        MovePlayer(finalRotation);
    }

    void MovePlayer(Quaternion finalRotation)
    {
        Vector3 finalPosition = rb.position;
        Vector3 forwardMovement = transform.forward * moveInput.y * moveSpeed;
        //Vector3 planarMovement = Vector3.ProjectOnPlane(forwardMovement, hitNormal);
        //finalPosition += planarMovement * Time.fixedDeltaTime;
        finalPosition += forwardMovement * Time.fixedDeltaTime;

        finalRotation *= Quaternion.Euler(0f, moveInput.x * turnSpeed * Time.fixedDeltaTime, 0f);

        rb.MovePosition(finalPosition);
        rb.MoveRotation(finalRotation);
    }
}
