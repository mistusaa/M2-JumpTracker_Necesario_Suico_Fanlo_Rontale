using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    EnemyManager enemyManager;
    
    void Start()
    {
        enemyManager = FindFirstObjectByType<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.RegisterEnemy(this.gameObject);
        }
    }

    public void Die()
    {
        enemyManager.UnregisterEnemy(this.gameObject);
        Destroy(this.gameObject);
    }
}
