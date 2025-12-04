using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    ObjectPool bullets;
    [Header("Variables")]
    [SerializeField] InputActionReference shoot;

    PowerupManager powerupManager;

    bool canShoot;

    [Header("Stats")]
    [SerializeField] float fireRate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bullets = GetComponent<ObjectPool>();
        powerupManager = GetComponent<PowerupManager>();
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

    public void ChangeFirerateChange(float t_change)
    {
        fireRate += t_change;
    }

    void FireBullet()
    {
        GameObject b = bullets.RequestObject();
        BulletMovement bulletScript = b.GetComponent<BulletMovement>();
        bulletScript.Spawn(transform.position, transform.up, "Enemy", 3);
        bulletScript.ApplyStatChanges(powerupManager.currentStatChanges);
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }
}
