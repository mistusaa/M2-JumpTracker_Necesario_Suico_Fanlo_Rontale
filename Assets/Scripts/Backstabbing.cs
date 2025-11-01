using UnityEngine;
using UnityEngine.InputSystem;

public class Backstabbing : MonoBehaviour
{
    [Header("Backstab Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float backstabRange = 3f;
    [SerializeField] private float lookingAtAngle = 0.5f; // How directly player must look at enemy
    [SerializeField] private float behindAngle = -0.3f; // How much behind enemy player must be
    [SerializeField] private LayerMask enemyLayerMask = 1;
    [SerializeField] private string enemyTag = "Enemy";
    
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    
    // Current state tracking
    private GameObject currentTarget; // Enemy player is looking at
    private bool canBackstab; // Whether backstab is possible
    private EnemyManager enemyManager;
    
    void Start()
    {
        // Setup
        if (playerCamera == null)
            playerCamera = Camera.main;
            
        enemyManager = FindFirstObjectByType<EnemyManager>();
        if (enemyManager == null)
        {
            Debug.LogWarning("No EnemyManager found!");
        }
        
        // Enable input
        if (attackAction != null)
        {
            attackAction.action.Enable();
        }
        
        Debug.Log("=== SIMPLIFIED BACKSTAB SYSTEM ===");
        Debug.Log("Flow: Look at enemy → Check backstab → LMB to execute");
    }
    
    void OnEnable()
    {
        if (attackAction != null)
            attackAction.action.Enable();
    }
    
    void OnDisable()
    {
        if (attackAction != null)
            attackAction.action.Disable();
    }

    void Update()
    {
        // Step 1: Periodically check if player is looking at an enemy
        CheckForTarget();
        
        // Step 2: If we have a target, check if backstab is possible
        if (currentTarget != null)
        {
            CheckBackstabPossibility();
        }
        else
        {
            canBackstab = false;
        }
        
        // Step 3: Handle attack input
        if (attackAction != null && attackAction.action.WasPressedThisFrame())
        {
            AttemptBackstab();
        }
        
        // Debug output
        if (showDebugInfo)
        {
            string targetName = currentTarget ? currentTarget.name : "None";
            Debug.Log($"Target: {targetName} | Can Backstab: {canBackstab}");
        }
    }
    
    void CheckForTarget()
    {
        currentTarget = null;
        
        // Find enemies in range
        Collider[] nearbyEnemies = Physics.OverlapSphere(transform.position, backstabRange, enemyLayerMask);
        
        foreach (Collider enemy in nearbyEnemies)
        {
            if (!enemy.CompareTag(enemyTag)) continue;
            
            // Check if player is looking at this enemy
            if (IsLookingAtEnemy(enemy.gameObject))
            {
                currentTarget = enemy.gameObject;
                break; // Take the first valid target
            }
        }
    }
    
    bool IsLookingAtEnemy(GameObject enemy)
    {
        Vector3 playerForward = playerCamera.transform.forward;
        Vector3 playerToEnemy = (enemy.transform.position - transform.position).normalized;
        
        float dotProduct = Vector3.Dot(playerForward, playerToEnemy);
        
        return dotProduct > lookingAtAngle;
    }
    
    void CheckBackstabPossibility()
    {
        if (currentTarget == null)
        {
            canBackstab = false;
            return;
        }
        
        // Check if player is behind the enemy
        Vector3 enemyForward = currentTarget.transform.forward;
        Vector3 enemyToPlayer = (transform.position - currentTarget.transform.position).normalized;
        
        float dotProduct = Vector3.Dot(enemyForward, enemyToPlayer);
        
        canBackstab = dotProduct < behindAngle; // Enemy facing away from player
    }
    
    void AttemptBackstab()
    {
        // Step 4: One final recheck to ensure latest info
        CheckForTarget();
        if (currentTarget != null)
        {
            CheckBackstabPossibility();
        }
        
        // Execute if conditions are met
        if (currentTarget != null && canBackstab)
        {
            ExecuteBackstab();
        }
        else
        {
            Debug.Log("Backstab failed - no valid target or not in position");
        }
    }
    
    void ExecuteBackstab()
    {
        Debug.Log($"BACKSTAB EXECUTED on {currentTarget.name}!");
        
        // Call enemy manager to handle the kill
        if (enemyManager != null)
        {
            enemyManager.KillEnemy(currentTarget);
        }
        else
        {
            // Fallback if no manager
            Destroy(currentTarget);
        }
        
        // Clear target after successful backstab
        currentTarget = null;
        canBackstab = false;
    }
    
    void OnDrawGizmos()
    {
        if (!showDebugInfo) return;
        
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, backstabRange);
        
        // Draw player forward direction
        if (playerCamera != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, playerCamera.transform.forward * 2f);
        }
        
        // Draw target information
        if (currentTarget != null)
        {
            // Line to target
            Gizmos.color = canBackstab ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, currentTarget.transform.position);
            
            // Enemy forward direction
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(currentTarget.transform.position, currentTarget.transform.forward * 2f);
        }
    }
}
    