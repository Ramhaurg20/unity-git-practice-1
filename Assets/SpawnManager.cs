using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemyObjects;
    public Transform[] spawnPoints;

    [Header("스폰 간격 설정")]
    public float minSpawnDelay = 0.5f;
    public float maxSpawnDelayRange = 3f;

    [Header("한 번에 스폰할 마릿수")]
    public int spawnCountPerWave = 2;

    private float maxSpawnDelay;
    private float curSpawnDelay;

    void Start()
    {
        maxSpawnDelay = Random.Range(minSpawnDelay, maxSpawnDelayRange);
    }

    void Update()
    {
        if (enemyObjects == null || enemyObjects.Length == 0) return;
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        curSpawnDelay += Time.deltaTime;
        if (curSpawnDelay >= maxSpawnDelay)
        {
            Debug.Log($"[SpawnManager] 스폰 호출 (시각: {Time.time:F2})");
            SpawnEnemyWave();
            curSpawnDelay = 0f;
            maxSpawnDelay = Random.Range(minSpawnDelay, maxSpawnDelayRange);
        }
    }

    void SpawnEnemyWave()
    {
        List<int> pointIndices = new List<int>();
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] != null)
                pointIndices.Add(i);
        }

        if (pointIndices.Count == 0) return;

        for (int i = 0; i < pointIndices.Count; i++)
        {
            int randIdx = Random.Range(i, pointIndices.Count);
            int temp = pointIndices[i];
            pointIndices[i] = pointIndices[randIdx];
            pointIndices[randIdx] = temp;
        }

        int countToSpawn = Mathf.Min(spawnCountPerWave, pointIndices.Count);

        for (int i = 0; i < countToSpawn; i++)
        {
            GameObject prefab = enemyObjects[Random.Range(0, enemyObjects.Length)];
            Transform targetPoint = spawnPoints[pointIndices[i]];

            if (prefab == null)
            {
                Debug.LogWarning("[SpawnManager] prefab이 null입니다!");
                continue;
            }

            if (targetPoint == null)
            {
                Debug.LogWarning("[SpawnManager] targetPoint가 null입니다!");
                continue;
            }

            GameObject spawned = Instantiate(prefab, targetPoint.position, targetPoint.rotation);
            Debug.Log($"[SpawnManager] 생성 완료: {spawned.name} / 위치: {targetPoint.position}");
        }
    }
}