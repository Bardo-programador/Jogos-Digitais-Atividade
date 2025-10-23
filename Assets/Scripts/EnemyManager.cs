using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    [Header("Configurações de Spawn")]
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnRadius = 5f;

    private List<GameObject> enemies = new List<GameObject>();
    private int enemiesToSpawn = 1; // quantidade inicial

    // Chamado pelo RespawnManager ao spawn do player
    public void SpawnEnemies()
    {
        // Destroi inimigos antigos, se houver
        foreach (var e in enemies)
        {
            if (e != null) Destroy(e);
        }
        enemies.Clear();

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Vector2 spawnPos = RandomPointAroundPlayer();
            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.SetTarget(player); // garante que todo inimigo recém-criado tenha target
            }
            
            enemies.Add(enemy);
        }
    }

    Vector2 RandomPointAroundPlayer()
    {
        Vector2 dir = Random.insideUnitCircle.normalized;
        return (Vector2)player.position + dir * spawnRadius;
    }

    // Chamado quando um inimigo morre
    public void OnEnemyKilled(GameObject enemy)
    {
        enemies.Remove(enemy);
        Destroy(enemy);

        // Se não sobrar nenhum inimigo, aumenta quantidade e spawna novamente
        if (enemies.Count == 0)
        {
            enemiesToSpawn++; // aumenta a quantia
            SpawnEnemies();
        }
    }

    // Chamado quando o player morre
    public void OnPlayerDied()
    {
        // Destroi todos os inimigos restantes
        enemiesToSpawn = 1;
        
        
    }

}