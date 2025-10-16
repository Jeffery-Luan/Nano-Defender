// Assets\Scripts\Player\DialogueUI.cs
using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public CanvasGroup group;
    public TextMeshProUGUI text;
    public float typeSpeed = 0f; // 0为瞬间显示

    public IEnumerator ShowLines(string[] lines)
    {
        group.alpha = 1; group.blocksRaycasts = true;
        foreach (var line in lines)
        {
            if (typeSpeed <= 0f) text.text = line;
            else yield return StartCoroutine(TypeLine(line));
            // 等待玩家按任意键继续
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0));
        }
        group.alpha = 0; group.blocksRaycasts = false;
    }

    IEnumerator TypeLine(string line)
    {
        text.text = "";
        foreach (var ch in line)
        {
            text.text += ch;
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}
