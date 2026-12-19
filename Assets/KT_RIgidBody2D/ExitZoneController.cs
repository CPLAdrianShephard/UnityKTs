using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitZoneController : MonoBehaviour
{
    private bool deadEnemyInZone;
    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null && enemy.IsDead)
        {
            deadEnemyInZone = true;
            Debug.Log("Dead enemy placed in exit zone");
        }
        if (other.CompareTag("Player") && deadEnemyInZone)
        {
            CompleteLevel();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            deadEnemyInZone = false;
        }
    }
    private void CompleteLevel()
    {
        Debug.Log("Level completed");
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
}