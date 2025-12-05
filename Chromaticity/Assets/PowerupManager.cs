using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    public Powerup currentStatChanges;
    PlayerShooting playerShooting;

    private void Start()
    {
        playerShooting = GetComponent<PlayerShooting>();
        currentStatChanges = ScriptableObject.CreateInstance<Powerup>();
    }

    public void AddPowerup(Powerup t_addedPowerUp)
    {
        currentStatChanges.damageChange += t_addedPowerUp.damageChange;
        currentStatChanges.firerateChange += t_addedPowerUp.firerateChange;
        currentStatChanges.destructionChange += t_addedPowerUp.destructionChange;

        // May need to be changed
        playerShooting.ChangeFirerateChange(t_addedPowerUp.firerateChange);
    }
}
