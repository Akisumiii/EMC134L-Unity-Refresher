using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public int[] enemiesPerWave = { 1, 1, 1 };
    public float spawnDelay = 0.8f;
    public float waveDelay = 3f;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        for (int wave = 0; wave < enemiesPerWave.Length; wave++)
        {
            for (int i = 0; i < enemiesPerWave[wave]; i++)
            {
                Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                yield return new WaitForSeconds(spawnDelay);
            }

            yield return new WaitForSeconds(waveDelay);
        }
    }
}
