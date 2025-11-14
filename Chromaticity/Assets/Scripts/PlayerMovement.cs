using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Vector3 velocity;
    [SerializeField] private float speed;

    [SerializeField] InputActionReference move;
    InputActionMap inputActions;
    private Vector3 movementInput;

    private Vector3 NormalVector;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        FindSurface();

        movementInput = new Vector3(move.action.ReadValue<Vector2>().x, 0f, move.action.ReadValue<Vector2>().y);
        MovePlayer();
    }

    void MovePlayer()
    {
        velocity = movementInput * speed;

        velocity.x *= NormalVector.x;
        velocity.y *= NormalVector.y;
        velocity.z *= NormalVector.z;

        rb.AddForce(velocity, ForceMode.VelocityChange);
    }

    void FindSurface()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit))
        {
            Vector3 norm = hit.transform.position + (hit.normal * 20);
            transform.LookAt(hit.transform);
            transform.SetPositionAndRotation(norm, transform.rotation);
            NormalVector = hit.normal;
        }
    }

}
