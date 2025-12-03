using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Scriptable Objects/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    [SerializeField] public float range;
    [SerializeField] public float fireRate;
    [SerializeField] public float speed;
    [SerializeField] public float minDistance;
    [SerializeField] public float maxDistance;
    [SerializeField] public GameObject pickupPrefab;
}
