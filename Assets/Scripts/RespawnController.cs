using UnityEngine;
using Unity.Cinemachine;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint; // posição de respawn
    [SerializeField] private GameObject playerPrefab; // prefab do player
    [SerializeField] private GameObject CinemachineGameObject;
    [SerializeField] public EnemyManager enemyManager;
    private GameObject playerInstance;


    void Start()
    {
        // Instancia o player na posição de respawn no começo
        RespawnPlayer();
    }

    void OnEnable()
    {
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
        if (CinemachineGameObject  != null) 
        {
            CinemachineCamera virtualCamera = CinemachineGameObject.GetComponent<CinemachineCamera>();
            virtualCamera.Follow = playerInstance.transform;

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
        SceneController sceneController = GetComponent<SceneController>();
        Destroy(gameObject);
        sceneController.LoadDeadScene();
    }
}