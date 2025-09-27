using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGrowth : MonoBehaviour
{
    [Header("Growth Settings")]
    public float baseCombatPower = 1f;     // 初始战斗力（展示用）
    public float combatPower = 1f;         // 当前战斗力（运行时数值）
    public float powerToScaleFactor = 0.1f; // 每点战斗力增加多少体型

    [Header("References")]
    public Transform visual; // 用于缩放的模型（如果留空，就用自身）

    void Awake()
    {
        combatPower = baseCombatPower;
        if (visual == null) visual = transform;
        UpdateScale();
    }

    public void AddCombatPower(float amount)
    {
        combatPower += amount;
        if (combatPower < 1f) combatPower = 1f;
        UpdateScale();
    }

    // 新增：直接设置当前战斗力（供 CombatCalculator 使用）
    public void SetCombatPower(float power)
    {
        combatPower = Mathf.Max(0f, power);
        UpdateScale();
    }

    public float GetCombatPower()
    {
        return combatPower;
    }

    void UpdateScale()
    {
        float scale = 1f + combatPower * powerToScaleFactor;
        visual.localScale = new Vector3(scale, scale, 1f);
    }
}
