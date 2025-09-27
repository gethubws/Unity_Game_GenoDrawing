using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyType { Normal, Elite, Boss }
    public EnemyType enemyType = EnemyType.Normal;

    [Header("Combat Power")]
    public float combatPower = 1f;                 // 当前战斗力（由生成器设定）

    [Header("Random range (for normal enemies)")]
    public Vector2 randomPowerRange = new Vector2(0.5f, 2f);

    [Header("Drops")]
    public char fixedDrop = '\0';                  // 精英敌人可设为必掉字母（Elite 使用）
    public string[] bossWords;                     // Boss 的单词基因组（掉落整词）

    [Header("Preferred words (influence drop probability)")]
    [Tooltip("这个敌人更可能掉出这些单词里的字母（但仍然可能掉出任何字母）。由生成器在 Spawn 时赋值。")]
    public List<string> preferredWords = new List<string>();

    void Start()
    {
        if (enemyType == EnemyType.Normal)
        {
            combatPower = Random.Range(randomPowerRange.x, randomPowerRange.y);
        }
        // Elite / Boss 的 combatPower 通常由 Spawner 或关卡逻辑设定
    }
}
