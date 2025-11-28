using Unity.VisualScripting;
using UnityEngine;

[RequireComponent (typeof(Collider))]
public class CollisionTerraformer : Terraformer
{
    public ComputeShader computeEditting;
    public float editRadius;
    Rigidbody rb;

    public ParticleSystem explosion;

    public float terraformAmount = 0.1f;
    public int damage;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        world = FindAnyObjectByType<MarchingCubesCompute>();
    }

    public override void Edit()
    {
        float densityChange = terraformAmount;
        if (breaking)
        {
            densityChange *= -1;
        }
        float radiusSq = editRadius * editRadius;

        computeEditting.SetFloat("radius", editRadius);
        computeEditting.SetFloat("densityChange", densityChange);
        computeEditting.SetFloat("radiusSq", radiusSq);
        computeEditting.SetVector("sphereCenter", transform.position);

        world.EditSphere(computeEditting, transform.position, editRadius);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (explosion != null)
        {
            explosion.gameObject.SetActive(true);
            explosion.transform.parent = null;
            explosion.transform.position = transform.position;
            explosion.Play();
        }

        if (collision.collider.tag == "Player" || collision.collider.tag == "Enemy")
        {
            collision.collider.GetComponent<Health>().TakeDamage(damage);
        }

        Edit();
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (explosion != null)
        {
            explosion.transform.parent = null;
            explosion.transform.position = transform.position;
            explosion.Play();
        }

        if (other.tag == "Player" || other.tag == "Enemy")
        {
            other.GetComponent<Health>().TakeDamage(damage);
        }

        Edit();
        gameObject.SetActive(false);
    }

    public void AddForceInDir(Vector3 dir)
    {
        rb.AddForce(dir * 100.0f);
    }
}
