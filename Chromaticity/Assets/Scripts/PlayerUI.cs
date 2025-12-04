using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI redScrapText;
    [SerializeField] TextMeshProUGUI greenScrapText;
    [SerializeField] TextMeshProUGUI blueScrapText;

    int health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<Health>().GetHealth();
    }

    // Update is called once per frame
    void Update()
    {
        healthText.text = "Health: " + health;
        redScrapText.text = "Red Scrap: " + ShopManager.redCount;
        greenScrapText.text = "Green Scrap: " + ShopManager.greenCount;
        blueScrapText.text = "Blue Scrap: " + ShopManager.blueCount;
    }
}
