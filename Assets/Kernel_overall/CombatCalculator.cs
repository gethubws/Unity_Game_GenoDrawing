using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerGrowth))]
public class CombatCalculator : MonoBehaviour
{
    [Header("References")]
    public GenomeManager genomeManager;
    PlayerGrowth playerGrowth;

    [Header("Base score settings")]
    public float baseCombatBase = 5f;            // 初始基础分（起步）
    public float basePerUnlockedWord = 1f;       // 每个已解锁单词增加多少基础分

    [Header("Letter scoring (optional override)")]
    [Tooltip("如果在 Inspector 没有手动配置 letterScores，脚本会根据 frequencyOrderedLetters 自动生成一套默认分数")]
    public LetterScoreEntry[] letterScores = new LetterScoreEntry[0];

    [Tooltip("按出现频率由高到低排列（常见 -> 罕见），用于自动构建默认 letter score")]
    public string frequencyOrderedLetters = "etaoinshrdlcumwfgypbvkjxqz";

    public float minLetterScore = 1f;   // 最常见字母的分数
    public float maxLetterScore = 6f;   // 最罕见字母的分数

    [Header("Word multipliers")]
    public float defaultWordMultiplier = 1.5f; // 未配置时每发现一个单词乘多少
    public WordMultiplier[] wordMultipliers = new WordMultiplier[0]; // 可为特定单词配置不同倍数

    [Header("Safeguards")]
    public float maxCombatPower = 100000f; // 结果上限（防止乘积爆炸）
    public bool logOnRecalculate = false;

    // 内部快速查表
    Dictionary<char, float> _letterScoreMap;
    Dictionary<string, float> _wordMultiplierMap;

    void Awake()
    {
        playerGrowth = GetComponent<PlayerGrowth>();

        BuildLetterScoreMap();
        BuildWordMultiplierMap();

        if (genomeManager != null)
        {
            // 订阅基因组变更事件（在 genomeManager.AddLetter 处触发）
            genomeManager.OnGenomeChanged.AddListener(RecalculateAndApply);
        }

        // 先做一次计算（保险）
        RecalculateAndApply();
    }

    void OnDestroy()
    {
        if (genomeManager != null)
            genomeManager.OnGenomeChanged.RemoveListener(RecalculateAndApply);
    }

    void BuildLetterScoreMap()
    {
        _letterScoreMap = new Dictionary<char, float>();
        // If user provided explicit letterScores, use them
        if (letterScores != null && letterScores.Length >= 26)
        {
            foreach (var e in letterScores)
            {
                char lc = char.ToLower(e.letter);
                if (lc < 'a' || lc > 'z') continue;
                _letterScoreMap[lc] = e.score;
            }
            // ensure all letters present (fill defaults if missing)
            for (char c = 'a'; c <= 'z'; c++)
            {
                if (!_letterScoreMap.ContainsKey(c)) _letterScoreMap[c] = minLetterScore;
            }
            return;
        }

        // else 自动构造：用 frequencyOrderedLetters（常见->罕见）映射到 min..max
        string s = frequencyOrderedLetters.ToLower();
        int n = s.Length;
        for (char c = 'a'; c <= 'z'; c++)
        {
            int idx = s.IndexOf(c);
            float score;
            if (idx >= 0)
            {
                // idx 0 -> most common -> minLetterScore
                float t = (n - 1 - idx) / (float)(n - 1); // 越靠后 t 越大 (rare -> larger t)
                score = Mathf.Lerp(minLetterScore, maxLetterScore, t);
            }
            else
            {
                // 未命中频率字符串，给中间值
                score = (minLetterScore + maxLetterScore) * 0.5f;
            }
            _letterScoreMap[c] = score;
        }
    }

    void BuildWordMultiplierMap()
    {
        _wordMultiplierMap = new Dictionary<string, float>();
        if (wordMultipliers != null)
        {
            foreach (var w in wordMultipliers)
            {
                if (!string.IsNullOrEmpty(w.word))
                    _wordMultiplierMap[w.word.ToLower()] = Mathf.Max(0.01f, w.multiplier);
            }
        }
    }

    /// <summary>
    /// 核心：重新计算并写回 PlayerGrowth
    /// 被 genomeManager.OnGenomeChanged 调用
    /// </summary>
    public void RecalculateAndApply()
    {
        if (genomeManager == null || playerGrowth == null) return;

        // 1) 基础分：基础 + 已解锁单词数 * per-word
        int unlockedCount = genomeManager.GetUnlockedWordCount();
        float baseScore = baseCombatBase + unlockedCount * basePerUnlockedWord;

        // 2) 加法：遍历基因组中每个字符累加分数
        float additive = 0f;
        var genome = genomeManager.genome;
        if (genome != null)
        {
            foreach (var ch in genome)
            {
                if (ch == '\0') continue;
                char lc = char.ToLower(ch);
                if (_letterScoreMap != null && _letterScoreMap.ContainsKey(lc))
                    additive += _letterScoreMap[lc];
                else
                    additive += minLetterScore; // 兜底
            }
        }

        // 3) 乘法：扫描当前基因组中的连续单词（使用 GenomeManager.CheckForWords）
        List<string> foundWords = genomeManager.CheckForWords();
        float multiplier = 1f;
        foreach (var w in foundWords)
        {
            string lw = w.ToLower();
            float m = defaultWordMultiplier;
            if (_wordMultiplierMap != null && _wordMultiplierMap.ContainsKey(lw))
                m = _wordMultiplierMap[lw];
            multiplier *= m;
        }

        // 4) 最终战力
        float finalPower = (baseScore + additive) * multiplier;

        // 防止极端值
        if (finalPower > maxCombatPower) finalPower = maxCombatPower;

        // 写回 PlayerGrowth（调用 Set 方法）
        playerGrowth.SetCombatPower(finalPower);

        if (logOnRecalculate)
        {
            Debug.Log($"[CombatCalculator] Recalc -> base={baseScore:F2}, add={additive:F2}, words={foundWords.Count}, mul={multiplier:F2} => final={finalPower:F2}");
            if (foundWords.Count > 0) Debug.Log($"[CombatCalculator] Found words: {string.Join(",", foundWords)}");
        }
    }

    // 手动触发（Inspector 按钮/其他脚本可调用）
    public void RecalculateNow() => RecalculateAndApply();
}

/// <summary>
/// 可在 Inspector 中设置单字母对应分值
/// </summary>
[System.Serializable]
public struct LetterScoreEntry
{
    public char letter;
    public float score;
}

/// <summary>
/// 可在 Inspector 中为某些单词自定义 multiplier
/// </summary>
[System.Serializable]
public struct WordMultiplier
{
    public string word;
    public float multiplier;
}
