using System.Collections;
using UnityEngine;

public class AstroidMovement : MonoBehaviour
{
    Rigidbody rb;
    Vector3 direction;
    public float speed;
    bool spawned = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Spawn(Vector3 pos, Vector3 dir)
    {
        spawned = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = pos;
        direction = dir * speed;
        transform.LookAt(transform.position + dir);

        gameObject.SetActive(true);
        StartCoroutine(Decay());
    }

    private void FixedUpdate()
    {
        rb.AddForce(direction);
    }

    IEnumerator Decay()
    {
        yield return new WaitForSeconds(10);

        gameObject.SetActive(false);
    }

    public bool isSpawned()
    {
        return spawned;
    }
}
