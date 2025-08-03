using System.Collections.Generic;
using UnityEngine;
public enum GameEndState { DiedInLevel, DiedInBattle, WonBattle }
public class PowerupManager : MonoBehaviour
{
    // The static instance of the manager (Singleton pattern)
    public static PowerupManager instance;

    // A list to store the tags of the collected power-ups
    public HashSet<string> collectedPowerups = new HashSet<string>();

    // NEW: This will store which portal was used (e.g., "Level1", "Level2")
    public string originLevel;
    public static GameEndState lastEndState;
    public static string lastLevelName;

    private void Awake()
    {
        // --- Singleton Setup ---
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // --- Persist Across Scenes ---
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Adds a power-up to the list of collected powers.
    /// </summary>
    /// <param name="powerupTag">The tag of the power-up GameObject.</param>
    public void AddPowerup(string powerupTag)
    {
        if (collectedPowerups.Count < 2) // We can only hold 2 powers
        {
            collectedPowerups.Add(powerupTag);
            Debug.Log("Collected power-up: " + powerupTag);
        }
        else
        {
            Debug.Log("Power-up slots are full. Cannot collect " + powerupTag);
        }
    }

    /// <summary>
    /// Checks if a specific power-up has been collected.
    /// </summary>
    /// <param name="powerupTag">The tag to check for.</param>
    /// <returns>True if the power-up is in the list.</returns>
    public bool HasPowerup(string powerupTag)
    {
        return collectedPowerups.Contains(powerupTag);
    }

    /// <summary>
    /// Clears all collected power-ups, e.g., for a new game.
    /// </summary>
    public void ClearPowerups()
    {
        collectedPowerups.Clear();
        originLevel = null;
    }
}