using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    ObjectPool bullets;
    [Header("Variables")]
    [SerializeField] InputActionReference shoot;

    bool canShoot;

    [Header("Stats")]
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
        if (shoot.action.IsPressed() && canShoot)
        {
            canShoot = false;
            StartCoroutine(Cooldown());
            FireBullet();
        }
    }

    void FireBullet()
    {
        GameObject b = bullets.RequestObject();
        b.GetComponent<BulletMovement>().Spawn(transform.position, transform.up, "Enemy", 3);
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }
}
