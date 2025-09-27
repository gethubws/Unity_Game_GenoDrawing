using UnityEngine;

public static class CombatEvaluator
{
    /// <summary>
    /// 判定是否可以吞噬
    /// </summary>
    /// <param name="attackerPower">攻击方战斗力</param>
    /// <param name="defenderPower">防御方战斗力</param>
    /// <param name="multiplier">安全系数（默认 1.0，设置 1.1 就表示必须比对方大 10% 才能吞噬）</param>
    public static bool CanEat(float attackerPower, float defenderPower, float multiplier = 1.0f)
    {
        return attackerPower > defenderPower * multiplier;
    }

    /// <summary>
    /// 简单计算 Boss 战斗力（示例：玩家战斗力 × 倍率）
    /// </summary>
    public static float CalculateBossPower(float playerPower, float bossMultiplier)
    {
        return playerPower * bossMultiplier;
    }
}
