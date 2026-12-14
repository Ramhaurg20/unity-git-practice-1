using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Serializable]
    public class EnemySpawnEntry
    {
        public string label;
        public GameObject prefab;

        [Header("일반 스폰 가중치")]
        [Min(0f)] public float weight = 10f;

        [Header("초반/후반 가중치 차등 적용 (예: Enemy3)")]
        public bool useTimeRamp = false;
        [Min(0f)] public float startWeight = 1f;     // 게임 시작 직후 비중 (낮을수록 초반에 덜 나옴)
        [Min(0f)] public float endWeight = 12f;      // 시간 경과 후 비중
        [Min(1f)] public float rampDuration = 30f;   // startWeight -> endWeight로 바뀌는 시간(초)
    }

    public List<EnemySpawnEntry> enemyEntries = new List<EnemySpawnEntry>();
    public Transform[] spawnPoints;

    [Header("스폰 간격 설정")]
    public float minSpawnDelay = 0.5f;
    public float maxSpawnDelayRange = 3f;

    [Header("한 번에 스폰할 마릿수")]
    public int spawnCountPerWave = 2;

    [Header("사이드 스폰 판별 X 기준")]
    public float sideSpawnThresholdX = 3.5f;

    private float maxSpawnDelay;
    private float curSpawnDelay;
    private float playTime;

    void Start()
    {
        maxSpawnDelay = UnityEngine.Random.Range(minSpawnDelay, maxSpawnDelayRange);
    }

    void Update()
    {
        playTime += Time.deltaTime;

        if (enemyEntries == null || enemyEntries.Count == 0) return;
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        curSpawnDelay += Time.deltaTime;
        if (curSpawnDelay >= maxSpawnDelay)
        {
            Debug.Log($"[SpawnManager] 스폰 호출 (시각: {Time.time:F2})");
            SpawnEnemyWave();
            curSpawnDelay = 0f;
            maxSpawnDelay = UnityEngine.Random.Range(minSpawnDelay, maxSpawnDelayRange);
        }
    }

    private float GetCurrentWeight(EnemySpawnEntry entry)
    {
        if (!entry.useTimeRamp)
            return Mathf.Max(0f, entry.weight);

        float t = Mathf.Clamp01(playTime / Mathf.Max(0.01f, entry.rampDuration));
        return Mathf.Lerp(entry.startWeight, entry.endWeight, t);
    }

    private GameObject PickWeightedEnemyPrefab()
    {
        float totalWeight = 0f;
        for (int i = 0; i < enemyEntries.Count; i++)
        {
            EnemySpawnEntry entry = enemyEntries[i];
            if (entry != null && entry.prefab != null)
            {
                totalWeight += GetCurrentWeight(entry);
            }
        }

        if (totalWeight <= 0f)
            return null;

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < enemyEntries.Count; i++)
        {
            EnemySpawnEntry entry = enemyEntries[i];
            if (entry == null || entry.prefab == null)
                continue;

            cumulative += GetCurrentWeight(entry);
            if (roll <= cumulative)
            {
                return entry.prefab;
            }
        }

        return null;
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
            int randIdx = UnityEngine.Random.Range(i, pointIndices.Count);
            int temp = pointIndices[i];
            pointIndices[i] = pointIndices[randIdx];
            pointIndices[randIdx] = temp;
        }

        int countToSpawn = Mathf.Min(spawnCountPerWave, pointIndices.Count);

        for (int i = 0; i < countToSpawn; i++)
        {
            GameObject prefab = PickWeightedEnemyPrefab();
            Transform targetPoint = spawnPoints[pointIndices[i]];

            if (prefab == null)
            {
                Debug.LogWarning("[SpawnManager] 스폰 가능한 prefab이 없거나 가중치가 0입니다!");
                continue;
            }

            if (targetPoint == null)
            {
                Debug.LogWarning("[SpawnManager] targetPoint가 null입니다!");
                continue;
            }

            GameObject spawned = Instantiate(prefab, targetPoint.position, targetPoint.rotation);
            bool isSideSpawn = Mathf.Abs(targetPoint.position.x) > sideSpawnThresholdX;

            Enemy1 enemy1 = spawned.GetComponent<Enemy1>();
            if (enemy1 != null)
            {
                enemy1.ConfigureSpawnMode(isSideSpawn, targetPoint.position.x);
            }

            EnemySideMover sideMover = spawned.GetComponent<EnemySideMover>();
            if (sideMover != null)
            {
                if (isSideSpawn)
                {
                    Vector2 dir = targetPoint.position.x < 0 ? Vector2.right : Vector2.left;
                    sideMover.ConfigureMovement(dir, true);
                }
                else
                {
                    sideMover.ConfigureMovement(Vector2.down, false);
                }
            }

            Debug.Log($"[SpawnManager] 생성 완료: {spawned.name} / 위치: {targetPoint.position}");
        }
    }
}