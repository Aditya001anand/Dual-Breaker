using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void LoadLevel1()
    {
           if (PowerupManager.instance != null)
    {
        PowerupManager.instance.ClearPowerups();
    }
        SceneManager.LoadScene("Level 1");
    }

    public void LoadLevel2()
    {
            if (PowerupManager.instance != null)
    {
        PowerupManager.instance.ClearPowerups();
    }
        SceneManager.LoadScene("Level 2");
    }

    public void LoadLevel3()
    {
                  if (PowerupManager.instance != null)
    {
        PowerupManager.instance.ClearPowerups();
    }
        SceneManager.LoadScene("Level 3");
    }

    public void LoadCredits()
    {
        SceneManager.LoadScene("Credits");
    }
    public void LoadLevels()
    {
        SceneManager.LoadScene("Levels");
    }
    public void LoadInformation()
    {
       SceneManager.LoadScene("Information");
    }

    public void QuitGame()
    {
        // This line quits the application.
        // It only works in a built game, not in the Unity Editor.
        Debug.Log("QUIT GAME");
        Application.Quit();
    }
}