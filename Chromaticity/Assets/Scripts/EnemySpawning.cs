using UnityEngine;

public class EnemySpawning : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    GameObject enemy;
    int enemyChance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        enemyChance = Random.Range(0, 1);
        if (enemyChance == 0)
        {
            enemy = Instantiate(enemyPrefab);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (enemyChance == 0)
        {
            if (transform.gameObject.GetComponent<AstroidMovement>().isSpawned())
            {
                Debug.Log("Spawn Enemy");
                enemy.SetActive(true);
                enemy.GetComponent<EnemyMovement>().Spawn(transform.position, transform.rotation);
            }
        }
    }
}
