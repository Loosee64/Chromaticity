using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void OnPlay()
    {
        SceneManager.LoadScene("Levels");
    }

    public void OnInstructions()
    {
        SceneManager.LoadScene("Instructions");
    }

    public void OnQuit()
    {
        Application.Quit();
    }
}
