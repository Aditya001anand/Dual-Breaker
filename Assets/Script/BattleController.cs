using UnityEngine;

public class BattleController : MonoBehaviour
{
    [Header("Monster Prefabs")]
    public GameObject monsterLevel1;
    public GameObject monsterLevel2;
    public GameObject monsterLevel3;

    [Header("Spawn Point")]
    public Transform monsterSpawnPoint;

    // A public reference to the active monster for other scripts to find
    public MonsterController activeMonster;

    void Start()
    {
        // Find out which level the player came from
        string origin = PowerupManager.instance.originLevel;
        Debug.Log("Origin Level read from manager: '" + PowerupManager.instance.originLevel + "'");

        // Use a switch statement to set up the correct battle
        switch (origin)
        {
            case "Level1":
                SpawnMonster(monsterLevel1, "Ironpower", "Hawkeyepower");
                break;

            case "Level2":
                SpawnMonster(monsterLevel2, "Hulkpower", "Ironpower");
                break;

            case "Level3":
                SpawnMonster(monsterLevel3, "Hawkeyepower", "Hulkpower");
                break;

            default:
                // Fallback in case something goes wrong
                Debug.LogError("Unknown origin level: " + origin + ". Spawning default monster.");
                SpawnMonster(monsterLevel1, "Ironpower", "Hawkeyepower");
                break;
        }
    }

    /// <summary>
    /// Spawns a monster prefab and sets its weaknesses.
    /// </summary>
    void SpawnMonster(GameObject monsterPrefab, string weak1, string weak2)
    {
        if (monsterPrefab == null) return;

        // Create an instance of the monster at the spawn point
        GameObject monsterInstance = Instantiate(monsterPrefab, monsterSpawnPoint.position, Quaternion.identity);

        // Get the MonsterController script from the new instance
        activeMonster = monsterInstance.GetComponent<MonsterController>();

        // Set the monster's weaknesses
        if (activeMonster != null)
        {
            activeMonster.SetWeaknesses(weak1, weak2);
        }
    }
}