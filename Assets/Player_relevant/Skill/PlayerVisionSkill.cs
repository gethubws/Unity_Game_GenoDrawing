using UnityEngine;
using TMPro;

public class PlayerVisionSkill : MonoBehaviour
{
    public bool visionUnlocked = false;
    public GameObject letterHintPrefab; // prefab 带 TextMeshPro 或 TMP 文本

    public void ShowHintOn(Enemy enemy)
    {
        if (!visionUnlocked || enemy == null) return;
        EnemyDropper d = enemy.GetComponent<EnemyDropper>();
        if (d == null) return;
        char predicted = d.GetMostLikelyLetter();
        Vector3 pos = enemy.transform.position + Vector3.up * 1.5f;
        GameObject hint = Instantiate(letterHintPrefab, pos, Quaternion.identity);
        var tmp = hint.GetComponent<TextMeshPro>();
        if (tmp != null) tmp.text = predicted.ToString();
        Destroy(hint, 1.5f);
    }
}
