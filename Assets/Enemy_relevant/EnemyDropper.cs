using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 负责决定敌人的掉落字母（非 boss 情况）。
/// 逻辑：所有字母都有基础权重；若字母出现在 enemy.preferredWords 中，则给该字母额外权重。
/// 随着 enemy.combatPower 增高，这些额外权重会被放大，从而让 preferredWords 中的字母掉率上升（仍有可能爆出其它字母）。
/// </summary>
[RequireComponent(typeof(Enemy))]
public class EnemyDropper : MonoBehaviour
{
    public Enemy enemy;
    [Header("Drop weight tuning")]
    public int baseLetterWeight = 10;       // 所有字母的基础权重（避免太小导致波动）
    public int perWordLetterBonus = 20;     // 单词中每个字母的基础加权（会乘以 powerBias）
    public float powerBiasScale = 0.2f;     // combatPower 对加权的放大系数（可调）

    void Awake()
    {
        if (enemy == null) enemy = GetComponent<Enemy>();
    }

    /// <summary>
    /// 返回一次掉落的字母（对于 Elite，如果 fixedDrop 非空则必掉；Boss 的掉落请用 Boss 逻辑）
    /// </summary>
    public char GetDropLetter()
    {
        // Elite 固定掉落
        if (enemy.enemyType == Enemy.EnemyType.Elite && enemy.fixedDrop != '\0')
        {
            return enemy.fixedDrop;
        }

        // Boss 的掉落通常是整词，这里作为降级处理：从 bossWords 中随机取字母
        if (enemy.enemyType == Enemy.EnemyType.Boss && enemy.bossWords != null && enemy.bossWords.Length > 0)
        {
            string w = enemy.bossWords[Random.Range(0, enemy.bossWords.Length)];
            return w[Random.Range(0, w.Length)];
        }

        int[] weights = ComputeWeights();

        // 抽样
        int total = 0;
        for (int i = 0; i < 26; i++) total += weights[i];
        if (total <= 0) return 'e';

        int r = Random.Range(0, total);
        int accum = 0;
        for (int i = 0; i < 26; i++)
        {
            accum += weights[i];
            if (r < accum)
                return (char)('a' + i);
        }
        return 'e';
    }

    /// <summary>
    /// 返回当前最可能掉落的字母（便于玩家技能预测）
    /// </summary>
    public char GetMostLikelyLetter()
    {
        int[] weights = ComputeWeights();
        int bestIdx = 0;
        for (int i = 1; i < 26; i++)
            if (weights[i] > weights[bestIdx]) bestIdx = i;
        return (char)('a' + bestIdx);
    }

    /// <summary>
    /// 计算每个字母的权重（基础权重 + 来自 preferredWords 的加权 * powerBias）
    /// </summary>
    int[] ComputeWeights()
    {
        int[] w = new int[26];
        for (int i = 0; i < 26; i++) w[i] = baseLetterWeight;

        if (enemy.preferredWords != null && enemy.preferredWords.Count > 0)
        {
            // powerBias 随 combatPower 增长（你可以调整映射方式）
            float powerFactor = 1f + (enemy.combatPower * powerBiasScale); // combatPower 越大，影响越明显
            int bonus = Mathf.RoundToInt(perWordLetterBonus * powerFactor);

            // 每个 preferred word 的字母只计一次（避免重复字母过度加权）
            foreach (string word in enemy.preferredWords)
            {
                if (string.IsNullOrEmpty(word)) continue;
                HashSet<char> seen = new HashSet<char>();
                foreach (char c0 in word)
                {
                    char c = char.ToLower(c0);
                    if (c < 'a' || c > 'z') continue;
                    if (!seen.Add(c)) continue;
                    w[c - 'a'] += bonus;
                }
            }
        }

        return w;
    }
}
