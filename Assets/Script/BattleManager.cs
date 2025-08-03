using UnityEngine;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Button hulkButton;
    public Button hawkeyeButton;
    public Button ironManButton;

    [Header("Player Reference")]
    public PlayerAttackController playerAttackController;

    void Start()
    {
        Debug.Log("BattleManager Starting...");

        if (playerAttackController == null)
        {
            Debug.Log("PlayerAttackController not assigned in Inspector, trying to find it...");
            playerAttackController = FindObjectOfType<PlayerAttackController>();
        }

        if (playerAttackController != null)
        {
            Debug.Log("PlayerAttackController reference is set!");
        }
        else
        {
            Debug.LogError("FATAL ERROR: PlayerAttackController could not be found!");
        }

        // Check button references
        if (hulkButton == null || hawkeyeButton == null || ironManButton == null)
        {
            Debug.LogError("FATAL ERROR: One or more UI Buttons are not assigned in the Inspector!");
        }

        // Set the initial state of the buttons based on collected powers
        bool hasHulk = PowerupManager.instance.HasPowerup("Hulkpower");
        hulkButton.interactable = hasHulk;
        Debug.Log("Hulk Power available: " + hasHulk);

        bool hasHawkeye = PowerupManager.instance.HasPowerup("Hawkeyepower");
        hawkeyeButton.interactable = hasHawkeye;
        Debug.Log("Hawkeye Power available: " + hasHawkeye);
        
        bool hasIronMan = PowerupManager.instance.HasPowerup("Ironpower");
        ironManButton.interactable = hasIronMan;
        Debug.Log("Iron Man Power available: " + hasIronMan);
    }

    public void OnHulkButtonPressed()
    {
        Debug.Log("1. OnHulkButtonPressed() has been called.");

        if (playerAttackController != null)
        {
            Debug.Log("2. Calling playerAttackController.AttackWithHulk()...");
            playerAttackController.AttackWithThor();
             hulkButton.interactable = false;        }
        else
        {
            Debug.LogError("3. ERROR: playerAttackController is null. Cannot attack.");
        }

        if (hulkButton != null)
        {
            Debug.Log("4. Disabling Hulk Button...");
            hulkButton.interactable = false;
        }
        else
        {
            Debug.LogError("5. ERROR: hulkButton reference is null. Cannot disable button.");
        }
    }

    public void OnHawkeyeButtonPressed()
    {
        Debug.Log("1. OnHawkeyeButtonPressed() has been called.");

        if (playerAttackController != null)
        {
            Debug.Log("2. Calling playerAttackController.AttackWithHawkeye()...");
            playerAttackController.AttackWithHawkeye();
            hawkeyeButton.interactable = false;
        }
        else
        {
            Debug.LogError("3. ERROR: playerAttackController is null. Cannot attack.");
        }

        if (hawkeyeButton != null)
        {
            Debug.Log("4. Disabling Hawkeye Button...");
            hawkeyeButton.interactable = false;
        }
        else
        {
            Debug.LogError("5. ERROR: hawkeyeButton reference is null. Cannot disable button.");
        }
    }

    public void OnIronManButtonPressed()
    {
        Debug.Log("1. OnIronManButtonPressed() has been called.");

        if (playerAttackController != null)
        {
            Debug.Log("2. Calling playerAttackController.AttackWithIronMan()...");
            playerAttackController.AttackWithIronMan();
            ironManButton.interactable = false;
        }
        else
        {
            Debug.LogError("3. ERROR: playerAttackController is null. Cannot attack.");
        }

        if (ironManButton != null)
        {
            Debug.Log("4. Disabling Iron Man Button...");
            ironManButton.interactable = false;
        }
        else
        {
            Debug.LogError("5. ERROR: ironManButton reference is null. Cannot disable button.");
        }
    }
}