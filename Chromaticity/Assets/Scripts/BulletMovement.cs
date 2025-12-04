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
    [SerializeField] float upHeight;
    [SerializeField] bool homing;

    bool targeted;
    Vector3 target;
    GameObject[] targets;
    string targetTag;
    Vector3 upVelocity;
    Vector3 spawnPosition;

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
            if (upHeight <= Vector3.Distance(spawnPosition, transform.position))
            {
                FindTarget();
            }
        }
        else
        {
            if (homing)
            {
                FindTarget();
            }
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
        spawnPosition = position;
        transform.position = position;
        targetTag = tag;
        gameObject.SetActive(true);
        rb = GetComponent<Rigidbody>();
        c = GetComponent<Collider>();
        Fire();
    }

    public void ApplyStatChanges(Powerup t_changes)
    {
        CollisionTerraformer collisionTerra = GetComponent<CollisionTerraformer>();
        collisionTerra.damage += t_changes.damageChange;
        collisionTerra.editRadius += t_changes.destructionChange;
    }

    public void Fire()
    {
        if (targets.Length > 0)
        {
            rb.linearVelocity = upVelocity * speed;
            StartCoroutine(Decay());
        }
    }

    IEnumerator Decay()
    {
        yield return new WaitForSeconds(decayTime);
        gameObject.SetActive(false);
    }
}
