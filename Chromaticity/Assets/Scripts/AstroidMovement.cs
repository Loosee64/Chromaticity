using System.Collections;
using UnityEngine;

public class AstroidMovement : MonoBehaviour
{
    Rigidbody rb;
    Vector3 direction;
    public float speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Spawn(Vector3 pos, Vector3 dir)
    {

        transform.position = pos;
        direction = dir * speed;
        transform.LookAt(direction);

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
}
