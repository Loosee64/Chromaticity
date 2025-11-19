using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] InputActionReference move;
    private Vector3 velocity;
    public float speed;
    public float height;

    [SerializeField] Transform playerTransform;
    [SerializeField] Transform worldCentre;
    private Vector3 movementInput;
    private Vector3 hitNormal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(worldCentre);
        Move();
    }
    void Move()
    {
        Vector3 direction = playerTransform.position - worldCentre.position;
        direction.Normalize();
        direction.Scale(new Vector3(100.0f, 100.0f, 100.0f));
        direction += worldCentre.position;

        transform.position = Vector3.Lerp(transform.position, direction, 0.1f);
    }
}
