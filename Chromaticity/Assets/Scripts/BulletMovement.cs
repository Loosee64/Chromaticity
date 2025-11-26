using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class BulletMovement : MonoBehaviour
{
    Rigidbody rb;
    Collider c;
    [SerializeField] float speed;
    [SerializeField] float upTime;
    [SerializeField] float decayTime;

    bool targeted;
    Vector3 target;
    GameObject[] targets;
    string targetTag;
    Vector3 upVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void OnEnable()
    {
        targeted = false;
        targets = GameObject.FindGameObjectsWithTag(targetTag);
    }

    // Update is called once per frame
    void Update()
    {
        if (!targeted)
        {
            StartCoroutine(UpTimer());
        }
        else
        {
            MoveTowardsTarget();
        }
    }

    void MoveTowardsTarget()
    {
        target.Normalize();
        target *= speed;

        rb.linearVelocity = target;
    }

    void FindTarget()
    {
        Vector3 temp;
        target = targets[0].transform.position;
        foreach (GameObject go in targets)
        {
            temp = go.transform.position - transform.position;
            if (temp.sqrMagnitude < target.sqrMagnitude)
            {
                target = temp;
                targeted = true;
            }
        }
    }
   
    public void Spawn(Vector3 position, Vector3 velocity, string tag, int excludeLayer)
    {
        upVelocity = velocity;
        transform.position = position;
        targetTag = tag;
        gameObject.SetActive(true);
        rb = GetComponent<Rigidbody>();
        c.excludeLayers = excludeLayer;
        Fire();
    }

    public void Fire()
    {
        rb.linearVelocity = upVelocity * speed;
        StartCoroutine(Decay());
    }

    IEnumerator UpTimer()
    {
        yield return new WaitForSeconds(upTime);
        FindTarget();
    }

    IEnumerator Decay()
    {
        yield return new WaitForSeconds(decayTime);
        gameObject.SetActive(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            Debug.Log("hit");
        }
    }
}
