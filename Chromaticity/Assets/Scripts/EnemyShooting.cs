using System.Collections;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    ObjectPool bullets;
    [Header("Variables")]
    [SerializeField] Transform playerTransform;

    bool canShoot;

    [Header("Stats")]
    [SerializeField] float range;
    [SerializeField] float fireRate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bullets = GetComponent<ObjectPool>();
        canShoot = true;
    }

    // Update is called once per frame
    void Update()
    {
        Target();
    }

    void Target()
    {
        Vector2 distance = transform.position - playerTransform.position;

        float magnitude = distance.sqrMagnitude;

        if (magnitude <= range && canShoot)
        {
            canShoot = false;
            StartCoroutine(FireBullet());
        }
    }

    IEnumerator FireBullet()
    {
        yield return new WaitForSeconds(fireRate);
        GameObject b = bullets.RequestObject();
        b.GetComponent<BulletMovement>().Spawn(transform.position, transform.up, "Player", 6);
        canShoot = true;
    }
}
