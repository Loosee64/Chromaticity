using UnityEngine;

[CreateAssetMenu(fileName = "Powerup", menuName = "Scriptable Objects/Powerup")]
public class Powerup : ScriptableObject
{
    public int redCost = 0;
    public int greenCost = 0;
    public int blueCost = 0;

    public int damageChange = 0;
    public float firerateChange = 0;
    public int destructionChange = 0;
}
