using UnityEngine;

static public class ShopManager
{
    public static int redCount = 0;
    public static int greenCount = 0;
    public static int blueCount = 0;

    static public void IncreaseScrap(ColourType type)
    {
        switch(type)
        {
            case ColourType.RED:
                redCount++;
                break;
            case ColourType.GREEN:
                greenCount++;
                break;
            case ColourType.BLUE:
                blueCount++;
                break;
        }
    }

    static public bool SpendScrap(int redSpent, int greenSpent, int blueSpent)
    {
        bool output = false;
        int tempRed = redCount;
        int tempGreen = greenCount;
        int tempBlue = blueCount;

        if (redSpent > 0 && redCount - redSpent >= 0)
        {
            tempRed -= redSpent;
            redSpent = 0;
        }

        if (greenSpent > 0 && greenCount - greenSpent >= 0)
        {
            tempGreen -= greenSpent;
            greenSpent = 0;
        }

        if (blueSpent > 0 && blueCount - blueSpent >= 0)
        {
            tempBlue -= blueSpent;
            blueSpent = 0;
        }

        if (redSpent == 0 && greenSpent == 0 && blueSpent == 0)
        {
            redCount = tempRed;
            greenCount = tempGreen;
            blueCount = tempBlue;

            output = true;
        }

        return output;
    }
}
