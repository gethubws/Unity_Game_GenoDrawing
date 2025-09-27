using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems; // 用到 EventSystem 创建时检查

public class GenomeManager : MonoBehaviour
{
    public int capacity = 32;
    public char[] genome;

    [Header("Dictionary for demo (lowercase)")]
    public List<string> dictionary = new List<string> { "fish", "red", "see", "look" };

    [Header("UI References")]
    public GameObject genomePanel;      // 指向 Canvas 下的 Panel（可选，脚本会隐式隐藏/显示）
    public Text[] uiSlots;              // 备用：普通 Text（若不使用 TMP）
    public TextMeshProUGUI[] tmpSlots;  // 推荐：TextMeshProUGUI

    [Header("Auto-generation (runtime)")]
    public bool autoGenerateSlots = true;   // 若为 true，脚本会在运行时自动生成槽位（当 tmpSlots 未填时）
    public GameObject slotPrefab = null;    // 可选：若你制作了 prefab（含 Image + TMP），可拖入此处使用
    public int gridColumns = 8;             // auto layout 列数（8 列 × 4 行 默认）
    public Vector2 cellSize = new Vector2(48, 48);
    public Vector2 spacing = new Vector2(4, 4);

    public UnityEvent<string> OnWordFound;
    // 事件：基因组发生变更（新增字符、覆盖等）时触发（无参）
    public UnityEvent OnGenomeChanged;

   
    // 已解锁单词集合（例如通过击败 boss 获得的单词，持久化可后续加）
    HashSet<string> unlockedWords = new HashSet<string>();
    void Awake()
    {
        genome = new char[capacity];
        for (int i = 0; i < capacity; i++) genome[i] = '\0';

        // 如果没有 Canvas，尽量提醒（也可自动创建 Canvas，但这里优先建议手动创建）
        if (genomePanel == null)
        {
            Debug.LogWarning("[GenomeManager] genomePanel 未指定。请在场景 Canvas 下创建一个 Panel 并把它拖到 genomePanel 字段。脚本将尝试在场景中自动创建 UI（如果 autoGenerateSlots = true）。");
        }

        // 确保有 EventSystem（用于 UI 交互）
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Debug.Log("[GenomeManager] 自动创建 EventSystem。");
        }

        // 如果需要，自动在 genomePanel 下生成槽位并绑定 tmpSlots
        if (autoGenerateSlots && genomePanel != null)
        {
            EnsureUISlots();
        }

        // 初次更新 UI
        UpdateUI();

        // 默认隐藏 panel（按 Tab 显示）
        if (genomePanel != null)
            genomePanel.SetActive(false);
    }
    
    void Update()
    {
        // 按 Tab 键切换显示/隐藏
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (genomePanel != null)
                genomePanel.SetActive(!genomePanel.activeSelf);
        }
        //test
        //if (Input.GetKeyDown(KeyCode.S))
        //{
        //    AddLetter('s');
        //}
        //if (Input.GetKeyDown(KeyCode.E))
        //{
        //    AddLetter('e');
        //}
        //if (Input.GetKeyDown(KeyCode.C))
        //{
        //    AddLetter('c');
        //}

    }

    // 自动生成槽位（仅当 tmpSlots 未事先填充时进行）
    void EnsureUISlots()
    {
        // 如果已手动填充 tmpSlots 且长度等于 capacity，则不自动生成
        if ((tmpSlots != null && tmpSlots.Length == capacity) ||
             (uiSlots != null && uiSlots.Length == capacity))
        {
            return;
        }

        // 如果 slotPrefab 被设置，优先用 prefab（prefab 应包含一个 TextMeshProUGUI 子组件或本身包含 TMP）
        if (slotPrefab != null)
        {
            // 清空已有子物体（避免重复）
            for (int i = genomePanel.transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(genomePanel.transform.GetChild(i).gameObject);

            List<TextMeshProUGUI> tmpListPref = new List<TextMeshProUGUI>();
            for (int i = 0; i < capacity; i++)
            {
                GameObject go = Instantiate(slotPrefab, genomePanel.transform);
                go.name = $"Slot_{i}";
                // 尝试在 prefab 本体或其子物体找到 TextMeshProUGUI
                TextMeshProUGUI t = go.GetComponentInChildren<TextMeshProUGUI>();
                if (t != null)
                {
                    t.text = "-";
                    tmpListPref.Add(t);
                }
                else
                {
                    // 尝试直接在物体上获取（降级处理）
                    TextMeshProUGUI t2 = go.GetComponent<TextMeshProUGUI>();
                    if (t2 != null) { t2.text = "-"; tmpListPref.Add(t2); }
                    else Debug.LogWarning("[GenomeManager] slotPrefab 中未找到 TextMeshProUGUI 组件，请确保 prefab 含有 TMP 文本组件。");
                }
            }
            tmpSlots = tmpListPref.ToArray();
            // 确保 genomePanel 上有 GridLayoutGroup（prefab 可能已包含）
            var grid = genomePanel.GetComponent<GridLayoutGroup>();
            if (grid == null)
            {
                grid = genomePanel.AddComponent<GridLayoutGroup>();
                grid.cellSize = cellSize;
                grid.spacing = spacing;
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = gridColumns;
            }
            return;
        }

        // 未提供 prefab，则在运行时动态创建 Image + TMP 结构
        // 先清空已有子物体（防止重复生成）
        for (int i = genomePanel.transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(genomePanel.transform.GetChild(i).gameObject);

        // 确保 Panel 有 GridLayoutGroup
        GridLayoutGroup gridLayout = genomePanel.GetComponent<GridLayoutGroup>();
        if (gridLayout == null)
        {
            gridLayout = genomePanel.AddComponent<GridLayoutGroup>();
        }
        gridLayout.cellSize = cellSize;
        gridLayout.spacing = spacing;
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = gridColumns;
        gridLayout.childAlignment = TextAnchor.MiddleCenter;

        List<TextMeshProUGUI> created = new List<TextMeshProUGUI>();

        for (int i = 0; i < capacity; i++)
        {
            // slot (Image background)
            GameObject slot = new GameObject($"Slot_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            slot.transform.SetParent(genomePanel.transform, false);
            var img = slot.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.03f); // 轻微背景

            // text (TMP)
            GameObject textGO = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textGO.transform.SetParent(slot.transform, false);
            var rt = textGO.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var tmp = textGO.GetComponent<TextMeshProUGUI>();
            tmp.text = "-";
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 8;
            tmp.fontSizeMax = 48;

            created.Add(tmp);
        }

        tmpSlots = created.ToArray();
    }

    // 将字母加入基因组：先填空槽，若满则左移覆盖最旧
    public void AddLetter(char c)
    {
        c = char.ToLower(c);
        bool added = false;
        for (int i = 0; i < capacity; i++)
        {
            if (genome[i] == '\0')
            {
                genome[i] = c;
                added = true;
                break;
            }
        }
        if (!added)
        {
            // 左移并放到末尾
            for (int i = 0; i < capacity - 1; i++) genome[i] = genome[i + 1];
            genome[capacity - 1] = c;
        }

        UpdateUI();

        // 通知订阅者：基因组已经更改（计算战力等昂贵操作应在此订阅）
        OnGenomeChanged?.Invoke();
    }

    // 检测基因组中是否有 dictionary 中的连续单词（min length = 3）
    // 返回找到的单词列表（连续出现）
    public List<string> CheckForWords()
    {
        List<string> found = new List<string>();

        // 把 genome 转换成一个连续字符串，'\0' 用作分隔符
        string genomeStr = new string(genome);

        // 按 '\0' 分隔，得到所有连续片段（相当于滑动窗口的候选区域）
        string[] segments = genomeStr.Split('\0');

        foreach (string segment in segments)
        {
            if (segment.Length < 3) continue; // 最小长度限制

            // 在该连续片段中检查所有子串
            for (int start = 0; start < segment.Length; start++)
            {
                for (int len = 3; len <= segment.Length - start; len++)
                {
                    string candidate = segment.Substring(start, len);
                    if (dictionary.Contains(candidate))
                    {
                        if (!found.Contains(candidate)) // 避免重复
                        {
                            found.Add(candidate);
                            OnWordFound?.Invoke(candidate);
                        }
                    }
                }
            }
        }

        return found;
    }



    void UpdateUI()
    {
        // 更新 TMP
        if (tmpSlots != null && tmpSlots.Length > 0)
        {
            for (int i = 0; i < tmpSlots.Length; i++)
            {
                if (i < capacity)
                {
                    tmpSlots[i].text = genome[i] == '\0' ? "-" : genome[i].ToString();
                }
            }
        }

        // 更新普通 UI.Text（备用）
        if (uiSlots != null && uiSlots.Length > 0)
        {
            for (int i = 0; i < uiSlots.Length; i++)
            {
                if (i < capacity)
                {
                    uiSlots[i].text = genome[i] == '\0' ? "-" : genome[i].ToString();
                }
            }
        }
    }

    // 可选：导出当前 genome 为字符串（便于调试/保存）
    public string GenomeAsString()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < capacity; i++)
        {
            sb.Append(genome[i] == '\0' ? '_' : genome[i]);
        }
        return sb.ToString();
    }

    // 给外部查询已解锁单词的数量 / 列表
    public int GetUnlockedWordCount()
    {
        return unlockedWords.Count;
    }

    public List<string> GetUnlockedWords()
    {
        return new List<string>(unlockedWords);
    }

    // 手动将一个单词标记为解锁（有时你可能希望外部直接解锁）
    public void UnlockWord(string word)
    {
        if (string.IsNullOrEmpty(word)) return;
        if (unlockedWords.Add(word))
        {
            Debug.Log($"[GenomeManager] UnlockWord called: {word}");
            // 触发 OnWordFound 以保持行为一致（可选）
            OnWordFound?.Invoke(word);
            OnGenomeChanged?.Invoke();
        }
    }

}
