using System.Collections;
using UnityEngine;

public class PlayerAttackController : MonoBehaviour
{
    [Header("Player Forms")]
    public GameObject normalForm;
    public GameObject hulkForm;
    public GameObject hawkeyeForm;
    public GameObject ironManForm;

    [Header("Projectile Prefabs")]
    public GameObject hulkProjectilePrefab;
    public GameObject hawkeyeProjectilePrefab;
    public GameObject ironManProjectilePrefab;

    [Header("Combat")]
    public Transform firePoint;
    private bool isAttacking = false;
    public AudioClip transformSound;

    // These public methods will be called by your UI buttons
    public void AttackWithThor()
    {
        // Use the tag you defined for the power-up item
        StartAttack("Hulkpower", hulkForm, hulkProjectilePrefab);
    }

    public void AttackWithHawkeye()
    {
        StartAttack("Hawkeyepower", hawkeyeForm, hawkeyeProjectilePrefab);
    }

    public void AttackWithIronMan()
    {
        StartAttack("Ironpower", ironManForm, ironManProjectilePrefab);
    }

    private void StartAttack(string powerTag, GameObject heroForm, GameObject projectilePrefab)
    {
        // Prevent starting a new attack while one is already happening
        if (isAttacking) return;
        StartCoroutine(AttackRoutine(powerTag, heroForm, projectilePrefab));
    }

    private IEnumerator AttackRoutine(string powerTag, GameObject heroForm, GameObject projectilePrefab)
    {
        isAttacking = true;

        // Transform
        normalForm.SetActive(false);
        AudioManager.instance.PlaySFX(transformSound);
        heroForm.SetActive(true);

        yield return new WaitForSeconds(0.1f); // Brief pause to show the pose

        // Fire
GameObject proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
proj.GetComponent<PlayerProjectile>().powerTypeTag = powerTag;

        yield return new WaitForSeconds(0.5f); // Wait for attack to finish

        // Revert to normal
        heroForm.SetActive(false);
        normalForm.SetActive(true);

        isAttacking = false;
    }
}