using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class TreeSpawnInfo
{
    public GameObject prefab;
    [Range(0, 100)]
    public float spawnChance = 100f; // Tỷ lệ xuất hiện (tổng có thể > 100)
}

public class TreeSpawner : MonoBehaviour
{
    [Header("Danh sách prefab và tỷ lệ spawn")]
    public List<TreeSpawnInfo> treeSpawnInfos = new List<TreeSpawnInfo>();
    public int totalTrees = 99;

    [Header("Vùng spawn (tilemap)")]
    public Vector2 spawnAreaMin; // Góc dưới bên trái tilemap
    public Vector2 spawnAreaMax; // Góc trên bên phải tilemap

    [Header("Cài đặt khoảng cách và tránh player")]
    public float minDistanceBetweenTrees = 2f;
    public float avoidPlayerDistance = 8f;

    [Header("Tránh vùng cấm")]
    public LayerMask noSpawnLayer; // Layer chứa hồ, nhà...
    public float checkRadius = 0.5f;

    [Header("Người chơi")]
    public Transform player;

    private List<Vector2> treePositions = new List<Vector2>();

    void Start()
    {
        SpawnInitialTrees();
    }

    void SpawnInitialTrees()
    {
        int spawned = 0;
        int attempts = 0;

        while (spawned < totalTrees && attempts < totalTrees * 20)
        {
            attempts++;

            Vector2 randomPos = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );

            if (!IsValidSpawnPosition(randomPos)) continue;

            GameObject prefab = GetRandomTreePrefab();
            Instantiate(prefab, randomPos, Quaternion.identity);
            treePositions.Add(randomPos);
            spawned++;
        }
    }

    public void TrySpawnTree()
    {
        StartCoroutine(SpawnAfterDelay(1f));
    }

    IEnumerator SpawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (treePositions.Count >= totalTrees)
            yield break;

        Vector2 randomPos;
        int tries = 0;

        do
        {
            tries++;
            randomPos = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );
        } while (!IsValidSpawnPosition(randomPos) && tries < 100);

        if (tries < 100)
        {
            GameObject prefab = GetRandomTreePrefab();
            Instantiate(prefab, randomPos, Quaternion.identity);
            treePositions.Add(randomPos);
        }
    }

    GameObject GetRandomTreePrefab()
    {
        float totalChance = 0f;
        foreach (var info in treeSpawnInfos)
            totalChance += info.spawnChance;

        float rand = Random.Range(0, totalChance);
        float cumulative = 0f;

        foreach (var info in treeSpawnInfos)
        {
            cumulative += info.spawnChance;
            if (rand <= cumulative)
                return info.prefab;
        }

        return treeSpawnInfos[0].prefab; // fallback
    }

    bool IsValidSpawnPosition(Vector2 pos)
    {
        if (Vector2.Distance(pos, player.position) < avoidPlayerDistance)
            return false;

        foreach (var p in treePositions)
        {
            if (Vector2.Distance(p, pos) < minDistanceBetweenTrees)
                return false;
        }

        if (Physics2D.OverlapCircle(pos, checkRadius, noSpawnLayer))
            return false;

        return true;
    }
}
