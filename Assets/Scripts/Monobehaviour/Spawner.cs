using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Positions")]
    [SerializeField] private Transform[] spawnPositions;

    [Header("Wave Timing")]
    [SerializeField] private float startDelay = 2f;//subirPaEnemigos
    [SerializeField] private float timeBetweenWaves = 5f;

    public void StartSpawning(WaveSO[] waveInformation)
    {
        if (waveInformation == null || waveInformation.Length == 0) {return;}

        StopAllCoroutines();
        StartCoroutine(SpawnAllWaves(waveInformation));
    }

    private IEnumerator SpawnAllWaves(WaveSO[] waves)
    {
        if (startDelay > 0f)
        {
            yield return new WaitForSeconds(startDelay);
        }

        for (int i = 0; i < waves.Length; i++)
        {
            WaveSO wave = waves[i];

            if (wave == null || wave.enemies == null || wave.enemies.Length == 0)
            {
                continue;
            }

            yield return StartCoroutine(WaveSpawningRoutine(wave));

            if (i < waves.Length - 1 && timeBetweenWaves > 0f)
            {
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        Debug.Log("NOHAYoleadas");
    }

    private IEnumerator WaveSpawningRoutine(WaveSO waveInformation)
    {
        int positionIndex = 0;

        foreach (EnemyData enemyData in waveInformation.enemies)
        {
            if (enemyData == null || enemyData.enemyPrefab == null || enemyData.amount <= 0)
            {
                continue;
            }

            for (int i = 0; i < enemyData.amount; i++)
            {
                Vector3 spawnPosition;

                if (waveInformation.waveType == WaveType.Static)
                {
                    if (waveInformation.staticPositions == null || waveInformation.staticPositions.Length == 0)
                    {
                        Debug.LogWarning("No hay posiciones estáticas.");
                        yield break;
                    }

                    spawnPosition = waveInformation.staticPositions[positionIndex % waveInformation.staticPositions.Length];
                    positionIndex++;
                }
                else
                {
                    if (spawnPositions == null || spawnPositions.Length == 0)
                    {
                        Debug.LogWarning("NohayPosiciones");
                        yield break;
                    }

                    int randomIndex = Random.Range(0, spawnPositions.Length);
                    spawnPosition = spawnPositions[randomIndex].position;
                }

                if (enemyData.enemyPrefab != null)
                {
                    Instantiate(enemyData.enemyPrefab, spawnPosition, Quaternion.identity);
                }

                if (!waveInformation.instantWave && waveInformation.timeBetweenEnemies > 0f)
                {
                    yield return new WaitForSeconds(waveInformation.timeBetweenEnemies);
                }
            }
        }

        Debug.Log("NOHAYoleadas");
    }
}