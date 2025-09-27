using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject normalPrefab;
    public GameObject elitePrefab;
    public GameObject bossPrefab;
    public Transform[] spawnPoints;

    [Header("Spawn tuning")]
    public int depth = 0;
    public float basePower = 1f;
    public float powerPerDepth = 0.5f;
    public float baseEliteChance = 0.08f;
    public float eliteChancePerDepth = 0.03f;

    [Header("Preferred words count")]
    public int normalPreferredCount = 1;
    public int elitePreferredCount = 3;
    public int bossWordCount = 3; // boss 基因中单词数（越深可增大）

    public void SpawnOnce()
    {
        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        bool spawnElite = Random.value < Mathf.Clamp01(baseEliteChance + depth * eliteChancePerDepth);
        GameObject prefab = spawnElite ? elitePrefab : normalPrefab;

        GameObject go = Instantiate(prefab, spawn.position, Quaternion.identity);
        Enemy enemy = go.GetComponent<Enemy>();
        if (enemy == null) return;

        // 设置战斗力（简单线性增长）
        float minP = basePower + depth * powerPerDepth;
        float maxP = minP + powerPerDepth;
        enemy.combatPower = Random.Range(minP, maxP);

        // 赋preferredWords（从全局单词池抽取）
        int take = spawnElite ? elitePreferredCount : normalPreferredCount;
        if (WordPoolManager.Instance != null)
        {
            enemy.preferredWords = WordPoolManager.Instance.GetRandomWords(take, depth);
        }

        // 若是 Boss, 设置 bossWords
        if (spawnElite == false && Random.value < 0.05f) // 举例：5% 概率生成 Boss（你可随 depth 调整）
        {
            GameObject boss = Instantiate(bossPrefab, spawn.position, Quaternion.identity);
            Enemy bEnemy = boss.GetComponent<Enemy>();
            if (bEnemy != null && WordPoolManager.Instance != null)
            {
                bEnemy.enemyType = Enemy.EnemyType.Boss;
                bEnemy.bossWords = WordPoolManager.Instance.GetRandomWords(bossWordCount, depth).ToArray();
                // boss 的 combatPower 可以按玩家平均战力或深度设定（在调用端设置）
            }
        }
    }
}
