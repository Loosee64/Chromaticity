using System.Collections;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    ObjectPool bullets;
    [Header("Variables")]
    Transform playerTransform;
    [SerializeField] EnemyStats enemyStats;
    [SerializeField] GameObject bulletPlace;
    [SerializeField] GameObject bulletBreak;

    bool canShoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int rand = -1;
        bullets = GetComponent<ObjectPool>();
        if (GameState.state == GameState.State.Random)
        {
            rand = Random.Range(0, 1);

        }
        if (rand == 0 || GameState.state == GameState.State.Place)
        {
            bullets.SetPrefab(bulletPlace);
        }
        if (rand == 1 || GameState.state == GameState.State.Break)
        {
            bullets.SetPrefab(bulletBreak);
        }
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
