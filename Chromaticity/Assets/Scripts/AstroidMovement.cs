using UnityEngine;

public class AstroidMovement : MonoBehaviour
{
    Rigidbody rb;
    Vector3 direction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Spawn(Vector3 pos, Vector3 dir)
    {
        transform.position = pos;
        direction = dir;
        transform.LookAt(direction);

        gameObject.SetActive(true);
    }

    private void FixedUpdate()
    {
        rb.AddForce(direction);
    }
}
