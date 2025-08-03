using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro; // Add this if you are using TextMeshPro for your text

public class EndScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI resultText; // Or public Text resultText;
    public Button restartButton;
    public Button levelsButton;
    public Button mainMenuButton;

    void Start()
    {
        // Read the game outcome from the PowerupManager
        GameEndState outcome = PowerupManager.lastEndState;

        switch (outcome)
        {
            case GameEndState.DiedInLevel:
                resultText.text = "You stumbled! Even heroes need practice.";
                restartButton.gameObject.SetActive(true);
                levelsButton.gameObject.SetActive(false);
                break;

            case GameEndState.DiedInBattle:
                resultText.text = "So close! The invaders live to fight another day.";
                restartButton.gameObject.SetActive(false);
                levelsButton.gameObject.SetActive(true);
                break;

            case GameEndState.WonBattle:
                resultText.text = "VICTORY! This city is safe... for now.Move to the next city";
                restartButton.gameObject.SetActive(false);
                levelsButton.gameObject.SetActive(true);
                break;
        }
    }

    // --- Button Methods ---
    // Link these to your UI buttons in the Inspector

    public void OnRestartPressed()
{
    // Clear any collected power-ups before restarting the level
    if (PowerupManager.instance != null)
    {
        PowerupManager.instance.ClearPowerups();
    }

    // Load the level we died in
    SceneManager.LoadScene(PowerupManager.lastLevelName);
}

    public void OnLevelsPressed()
    {
        // We assume you have a scene named "LevelSelect"
        SceneManager.LoadScene("Levels");
    }

    public void OnMainMenuPressed()
    {
        SceneManager.LoadScene("Main Menu");
    }
}