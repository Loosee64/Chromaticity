using System.Collections;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    ObjectPool bullets;
    [Header("Variables")]
    Transform playerTransform;
    [SerializeField] EnemyStats enemyStats;

    bool canShoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bullets = GetComponent<ObjectPool>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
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

        if (magnitude <= enemyStats.range && canShoot)
        {
            canShoot = false;
            StartCoroutine(FireBullet());
        }
    }

    IEnumerator FireBullet()
    {
        yield return new WaitForSeconds(enemyStats.fireRate);
        GameObject b = bullets.RequestObject();
        b.GetComponent<BulletMovement>().Spawn(transform.position, transform.up, "Player", 6);
        canShoot = true;
    }
}
