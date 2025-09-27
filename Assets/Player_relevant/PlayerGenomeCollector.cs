using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerGrowth))]
public class PlayerGenomeCollector : MonoBehaviour
{
    private PlayerGrowth growth;
    public GenomeManager genomeManager;

    [Header("吞噬判定参数")]
    public float eatMultiplier = 1.05f; // 玩家必须比敌人战力高多少倍才可吞噬

    void Awake()
    {
        growth = GetComponent<PlayerGrowth>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Player 碰到: {other.name}");
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy == null) return;

        float playerPower = growth.GetCombatPower();
        float enemyPower = enemy.combatPower;

        // 能否吞噬？
        if (CombatEvaluator.CanEat(playerPower, enemyPower, eatMultiplier))
        {
            EnemyDropper dropper = enemy.GetComponent<EnemyDropper>();
            if (enemy.enemyType == Enemy.EnemyType.Normal || enemy.enemyType == Enemy.EnemyType.Elite)
            {
                // 掉落一个字母
                char letter = dropper.GetDropLetter();
                if (genomeManager != null)
                {
                    genomeManager.AddLetter(letter);
                    Debug.Log($"✅ 吞噬敌人，获得字母: {letter}");
                }
            }
            else if (enemy.enemyType == Enemy.EnemyType.Boss)
            {
                // 掉落一个单词
                if (enemy.bossWords != null && enemy.bossWords.Length > 0)
                {
                    string chosenWord = enemy.bossWords[Random.Range(0, enemy.bossWords.Length)];
                    if (genomeManager != null)
                    {
                        genomeManager.UnlockWord(chosenWord);
                        foreach (char c in chosenWord)
                        {
                            genomeManager.AddLetter(c);
                        }
                        Debug.Log($"👑 击败 Boss，获得单词: {chosenWord}");
                    }
                }
            }

            Destroy(enemy.gameObject);
        }
        else
        {
            Debug.Log("⚠️ 战斗力不足，无法吞噬敌人！");
            // TODO: 可以在这里加玩家受伤逻辑
        }
    }
}
