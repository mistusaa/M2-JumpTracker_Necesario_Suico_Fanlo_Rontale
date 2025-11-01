
using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemy Management")]
    [SerializeField] private List<GameObject> registeredEnemies = new List<GameObject>();
    
    void Start()
    {
        Debug.Log("EnemyManager initialized - Ready to track enemy positions");
    }
    
    
    public void KillEnemy(GameObject enemy)
    {
        if (registeredEnemies.Contains(enemy))
        {
            registeredEnemies.Remove(enemy);
            Destroy(enemy);
            Debug.Log($"Enemy {enemy.name} has been killed.");
        }
        else
        {
            Debug.LogWarning("Attempted to kill an unregistered enemy.");
        }
    }
    public Vector3 GetEnemyPosition(GameObject enemy)
    {
        if (enemy == null) return Vector3.zero;
        
        // Here you could add:
        // - Position caching for performance
        // - Network sync for multiplayer
        // - Animation offset corrections
        // - Special enemy type handling
        
        return enemy.transform.position;
    }
    
    /// <summary>
    /// Register an enemy with the manager
    /// </summary>
    public void RegisterEnemy(GameObject enemy)
    {
        if (enemy != null && !registeredEnemies.Contains(enemy))
        {
            registeredEnemies.Add(enemy);
            Debug.Log($"Enemy registered: {enemy.name}");
        }
    }
    
    /// <summary>
    /// Unregister an enemy (when destroyed, etc.)
    /// </summary>
    public void UnregisterEnemy(GameObject enemy)
    {
        if (registeredEnemies.Contains(enemy))
        {
            registeredEnemies.Remove(enemy);
            Debug.Log($"Enemy unregistered: {enemy.name}");
        }
    }
    

}