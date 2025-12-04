using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    public Powerup currentStatChanges = new Powerup();
    PlayerShooting playerShooting;

    private void Start()
    {
        playerShooting = GetComponent<PlayerShooting>();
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
