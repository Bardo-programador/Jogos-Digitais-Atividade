using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint; // posição de respawn
    [SerializeField] private GameObject playerPrefab; // prefab do player
    [SerializeField] private Camera mainCamera; 
    [SerializeField] public EnemyManager enemyManager;
    private GameObject playerInstance;

    [SerializeField] private float cameraSize = 50f;

    void Start()
    {
        // Instancia o player na posição de respawn no começo
        RespawnPlayer();
    }

    public void RespawnPlayer()
    {
        if (playerInstance != null)
        {
            Destroy(playerInstance);
        }

        // Instancia o player no respawn
        playerInstance = Instantiate(playerPrefab, respawnPoint.position, Quaternion.identity);

        // Atualiza a câmerar para seguir o novo player
        if (mainCamera != null) 
        {
            CameraFollow cameraFollow = mainCamera.GetComponent<CameraFollow>();
            if (cameraFollow != null)
            {
                cameraFollow.SetSize(cameraSize);
                cameraFollow.SetTarget(playerInstance.transform);
            }
        

        }
       // Avisa o EnemyManager
        if (enemyManager != null)
        {
            enemyManager.player = playerInstance.transform;
            enemyManager.SpawnEnemies();
        }
    }

    public void PlayerDied()
    {
        if (enemyManager != null)
        {
            enemyManager.OnPlayerDied();
        }
        RespawnPlayer();
    }
}