using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class EnemyDropperTester : EditorWindow
{
    int testCount = 10;   // 生成多少个敌人
    int depth = 0;        // 模拟深度
    int preferredCount = 2; // 每个敌人分配多少个单词
    float minPower = 1f;
    float maxPower = 10f;

    [MenuItem("Tools/Enemy Dropper Tester")]
    public static void ShowWindow()
    {
        GetWindow<EnemyDropperTester>("Enemy Dropper Tester");
    }

    void OnGUI()
    {
        GUILayout.Label("Enemy Dropper Test Settings", EditorStyles.boldLabel);

        testCount = EditorGUILayout.IntField("Number of enemies", testCount);
        depth = EditorGUILayout.IntField("Depth", depth);
        preferredCount = EditorGUILayout.IntField("Preferred words per enemy", preferredCount);
        minPower = EditorGUILayout.FloatField("Min Combat Power", minPower);
        maxPower = EditorGUILayout.FloatField("Max Combat Power", maxPower);

        if (GUILayout.Button("Run Test"))
        {
            RunTest();
        }
    }

    void RunTest()
    {
        if (WordPoolManager.Instance == null || WordPoolManager.Instance.wordPool.Count == 0)
        {
            Debug.LogError("⚠️ WordPoolManager 没有找到或 wordPool 为空，请先在场景中放置并加载单词池！");
            return;
        }

        Debug.Log($"=== Enemy Dropper Test (Depth={depth}, Count={testCount}) ===");

        for (int i = 0; i < testCount; i++)
        {
            // 构造一个临时敌人对象
            GameObject go = new GameObject($"TestEnemy_{i}");
            Enemy e = go.AddComponent<Enemy>();
            EnemyDropper dropper = go.AddComponent<EnemyDropper>();

            e.enemyType = Enemy.EnemyType.Normal;
            e.combatPower = Random.Range(minPower, maxPower);

            // 分配 preferredWords
            e.preferredWords = WordPoolManager.Instance.GetRandomWords(preferredCount, depth);

            // 获取预测字母
            char mostLikely = dropper.GetMostLikelyLetter();
            char dropExample = dropper.GetDropLetter(); // 模拟一次真实掉落

            Debug.Log($"Enemy {i}: Power={e.combatPower:F2}, Pref=[{string.Join(",", e.preferredWords)}] " +
                      $"-> MostLikely={mostLikely}, ExampleDrop={dropExample}");

            DestroyImmediate(go); // 清理
        }
    }
}
