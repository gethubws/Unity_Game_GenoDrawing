using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnController : MonoBehaviour
{
    [Header("References")]
    public EnemySpawner spawner; // 场景里已有的 EnemySpawner 脚本

    [Header("Spawn Settings")]
    public float spawnInterval = 5f;  // 每隔多久刷一波
    public int enemiesPerWave = 3;    // 每波刷几个

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnWave();
            timer = 0f;
        }
    }

    void SpawnWave()
    {
        if (spawner == null)
        {
            Debug.LogWarning("[SpawnController] 没有绑定 EnemySpawner！");
            return;
        }

        for (int i = 0; i < enemiesPerWave; i++)
        {
            spawner.SpawnOnce();
        }

        Debug.Log($"[SpawnController] 刷新了一波敌人（数量={enemiesPerWave}, depth={spawner.depth}）");
    }
}
