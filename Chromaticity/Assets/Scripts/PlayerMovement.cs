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
        FindSurfaceNormal();
        RotateToSurface();
        MovePlayer();
    }

    void MovePlayer()
    {
        movementInput = new Vector3(move.action.ReadValue<Vector2>().x, 0f, move.action.ReadValue<Vector2>().y);
        velocity = movementInput * speed;

        velocity = transform.TransformDirection(velocity);

        Vector3 projectedVelocity = Vector3.ProjectOnPlane(velocity, hitNormal.normalized);

        rb.AddForce(projectedVelocity, ForceMode.VelocityChange);
    }

    void RotateToSurface()
    {
        Quaternion rotation = Quaternion.FromToRotation(transform.up, hitNormal) * transform.rotation;
        transform.rotation = rotation;
    }

    void FindSurfaceNormal()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, -transform.up, out hit))
        {
            hitNormal = hit.normal;
            transform.position = hit.point + hitNormal;
        }
    }

}
