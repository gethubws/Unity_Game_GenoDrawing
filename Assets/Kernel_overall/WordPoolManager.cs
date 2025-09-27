using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 管理全局单词池（可在 Inspector 中填充或在运行时从文件加载）
/// </summary>
public class WordPoolManager : MonoBehaviour
{
    public static WordPoolManager Instance { get; private set; }

    [Tooltip("全局单词池，建议在启动时从文件加载或在 Inspector 粘贴。")]
    public List<string> wordPool = new List<string>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// 从单词池中随机抽取 count 个单词（不会重复）。深度参数可用于后续做加权（这里简单实现）。
    /// </summary>
    public List<string> GetRandomWords(int count, int depth = 0)
    {
        List<string> result = new List<string>();
        if (wordPool == null || wordPool.Count == 0) return result;

        // 如果count >= pool size -> 返回全部（去重）
        count = Mathf.Clamp(count, 1, wordPool.Count);

        List<int> indices = new List<int>(wordPool.Count);
        for (int i = 0; i < wordPool.Count; i++) indices.Add(i);

        // 简单随机抽样：如果你想要深度偏好，可以在这里实现按 depth 加权抽样
        for (int i = 0; i < count; i++)
        {
            int r = Random.Range(0, indices.Count);
            result.Add(wordPool[indices[r]]);
            indices.RemoveAt(r);
        }

        return result;
    }
}
