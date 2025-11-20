using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AstroidSpawning : MonoBehaviour
{
    public Transform worldCenter;
    [SerializeField] ObjectPool astroidPool;
    public float timeBetweenSpawns;
    public float minDistance;
    public float maxDistance;


    private void Awake()
    {
        StartCoroutine(Spawning());
    }

    IEnumerator Spawning()
    {
        while (!astroidPool.IsEmpty())
        {
            Vector3 dir = Random.insideUnitSphere.normalized;
            float dist = Random.Range(minDistance, maxDistance);

            Vector3 position = worldCenter.position + dir * dist;

            Vector3 directionToCenter = (worldCenter.position - position).normalized;

            GameObject astroid = astroidPool.RequestObject();
            astroid.GetComponent<AstroidMovement>().Spawn(position, directionToCenter);

            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        yield return null;
        // Call again till astroidPool has astroids
        StartCoroutine(Spawning());
    }
}
