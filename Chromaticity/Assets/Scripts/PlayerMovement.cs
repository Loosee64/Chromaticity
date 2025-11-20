using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 velocity;
    [SerializeField] private float speed;

    [SerializeField] InputActionReference move;
    private Vector3 movementInput;
    private Vector3 hitNormal;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        SurfaceStick.GetNormalAndPlace(transform, out hitNormal);
        SurfaceStick.RotateToSurface(transform, hitNormal);
        MovePlayer();
    }

    void MovePlayer()
    {
        movementInput = new Vector3(0f, 0f, move.action.ReadValue<Vector2>().y);
        velocity = movementInput * speed;

        transform.Rotate(0f, speed * move.action.ReadValue<Vector2>().x, 0f, Space.Self);

        velocity = transform.TransformDirection(velocity);

        Vector3 projectedVelocity = Vector3.ProjectOnPlane(velocity, hitNormal.normalized);

        rb.AddForce(projectedVelocity, ForceMode.VelocityChange);
    }
}
