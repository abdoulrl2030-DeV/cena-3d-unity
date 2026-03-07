using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gerencia spawning de inimigos
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemies = 10;
    [SerializeField] private float spawnRadius = 5f;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private float spawnTimer = 0f;

    public int ActiveEnemyCount => activeEnemies.Count;

    private void Update()
    {
        // Remove inimigos mortos da lista
        activeEnemies.RemoveAll(enemy => enemy == null);

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f && activeEnemies.Count < maxEnemies)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    /// <summary>
    /// Spawna um inimigo aleatório
    /// </summary>
    private void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0)
        {
            Debug.LogError("Nenhum prefab de inimigo atribuído!");
            return;
        }

        // Seleciona um prefab aleatório
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        // Gera posição aleatória
        Vector3 spawnPosition = transform.position + Random.insideUnitCircle * spawnRadius;
        spawnPosition.z = 0f;

        // Instancia o inimigo
        GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);
        activeEnemies.Add(enemy);
    }

    /// <summary>
    /// Limpa todos os inimigos
    /// </summary>
    public void ClearEnemies()
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }

        activeEnemies.Clear();
    }

    /// <summary>
    /// Define os prefabs de inimigos
    /// </summary>
    public void SetEnemyPrefabs(GameObject[] prefabs)
    {
        enemyPrefabs = prefabs;
    }
}
