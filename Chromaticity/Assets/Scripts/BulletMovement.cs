using UnityEngine;
using UnityEngine.Rendering;

public class BulletMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float speed;

    bool targeted;
    Vector3 target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targeted = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (targeted)
        {

        }
    }

    public void SetTarget(Vector3 t)
    {
        target = t;
        targeted = true;
    }

    public void Fire(Vector3 up)
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
        rb.linearVelocity = up * speed;
    }
}
