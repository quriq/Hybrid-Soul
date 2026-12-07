using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Wave Settings")]
    public GameObject enemyPrefab;
    public float spawnRadius = 20f;
    public Transform player;
    public int enemiesPerWave = 3;


    void Start()
    {
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        for (int i = 1; i <= enemiesPerWave; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPosition = new Vector3(player.position.x + randomOffset.x, player.position.y, player.position.z + randomOffset.y);
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            yield return new WaitForSeconds(5f);
        }
    }

    void Update()
    {
        
    }
}
