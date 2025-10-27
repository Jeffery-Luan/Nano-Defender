// Assets\Scripts\Player\DialogueUI.cs
using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    [Header("Refs")]
    public CanvasGroup group;
    public TextMeshProUGUI text;

    [Header("Settings")]
    public float typeSpeed = 0f;                  // 0 = 瞬显；>0 = 打字机
    public KeyCode advanceKey = KeyCode.E;        // 按 E 推进

    public IEnumerator ShowLines(string[] lines)
    {
        group.alpha = 1f; 
        group.blocksRaycasts = true;

        foreach (var line in lines)
        {
            // 打字或瞬显
            if (typeSpeed <= 0f)
            {
                text.text = line;
            }
            else
            {
                yield return StartCoroutine(TypeLine(line));
            }

            // 等待玩家按 E 继续下一句（去抖：松开再继续）
            yield return new WaitUntil(() => Input.GetKeyDown(advanceKey));
            yield return new WaitWhile(() => Input.GetKey(advanceKey));
        }

        group.alpha = 0f; 
        group.blocksRaycasts = false;
    }

    IEnumerator TypeLine(string line)
    {
        text.text = "";
        for (int i = 0; i < line.Length; i++)
        {
            // 正在打字时按 E：立刻显示整句并结束打字
            if (Input.GetKeyDown(advanceKey))
            {
                text.text = line;
                yield break;
            }

            text.text += line[i];
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}
