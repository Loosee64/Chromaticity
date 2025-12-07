using TMPro;
using UnityEngine;

public class PowerupUI : MonoBehaviour
{
    [SerializeField] PowerupManager powerupManager;
    [SerializeField] Powerup powerup;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI priceText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nameText.text = powerup.name;
        priceText.text = "R: " + powerup.redCost + "\nG: " + powerup.greenCost + "\nB: " + powerup.blueCost;
    }

    public void Buy()
    {
        if (ShopManager.SpendScrap(powerup.redCost, powerup.greenCost, powerup.blueCost))
        {
            // Bought
            powerupManager.AddPowerup(powerup);
        }
        else
        {
            // Not enough
        }
    }
}
