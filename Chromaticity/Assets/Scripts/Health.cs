using System.Collections;
using TMPro;
using UnityEngine;

public class Health : MonoBehaviour
{
    bool alive = true;
    public int maxHealth;
    private int health;

    private bool canTakeDamage = true;
    public float invincibleTime;

    // Start is called before the first frame update
    void Awake()
    {
        health = maxHealth;
    }

    public bool IsAlive() { return alive; }

    public int GetHealth() { return health; }
    public void TakeDamage(int damage)
    {
        Debug.Log("DMG: " + damage);
        if (canTakeDamage && alive)
        {
            health -= damage;
            StartCoroutine(InvincibilityTimer());

            if (health <= 0)
            {
                alive = false;
                GetComponentInChildren<PickupManager>()?.SpawnPickups();
                gameObject.SetActive(false);
            }
        }
    }

    public void Heal(int healAmount)
    {
        health += healAmount;
    }

    IEnumerator InvincibilityTimer()
    {
        canTakeDamage = false;

        yield return new WaitForSeconds(invincibleTime);

        canTakeDamage = true;
    }
}
