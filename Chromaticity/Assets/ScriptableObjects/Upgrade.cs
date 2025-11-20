using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade", menuName = "Scriptable Objects/Upgrade")]
public class Upgrade : ScriptableObject
{
    [Header("Duration types")]
    public bool permanent;
    public bool shots;
    public int amountOfShots;
    public bool timer;
    public float timerDuration;

    [Header("Base Upgrades")]
    public float heal;
    public float speed;
    public float fireRate;
    public float damage;
}
