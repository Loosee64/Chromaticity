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


    private void OnEnable()
    {
        StartCoroutine(Spawning());
    }

    IEnumerator Spawning()
    {
        while (true)
        {
            Vector3 dir = Random.insideUnitSphere.normalized;
            float dist = Random.Range(minDistance, maxDistance);

            Vector3 position = worldCenter.position + dir * dist;

            Vector3 directionToCenter = (worldCenter.position - position).normalized;

            GameObject astroid = astroidPool.RequestObject();
            astroid.GetComponent<AstroidMovement>().Spawn(position, directionToCenter);

            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}
