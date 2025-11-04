// Assets/Scripts/Player/DialogueUI.cs
using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    [Header("Refs")]
    public CanvasGroup group;
    public TextMeshProUGUI text;

    [Header("Settings")]
    [Tooltip("0 = 瞬显；>0 = 打字机每字符间隔秒数")]
    public float typeSpeed = 0f;
    public KeyCode advanceKey = KeyCode.E;

    // —— 互斥与状态 —— //
    private Coroutine currentRoutine;
    private bool isTyping;

    void Awake()
    {
        if (!group) group = GetComponent<CanvasGroup>();
        HideInstant();
        if (text) { text.text = ""; text.maxVisibleCharacters = 0; }
    }

    void OnDisable()
    {
        // 任何时候禁用，都强制复位，防止残留协程/状态
        SafeStopAll();
        HideInstant();
        if (text) { text.text = ""; text.maxVisibleCharacters = 0; }
        isTyping = false;
    }

    /// <summary>
    /// 更安全的入口：自动打断上一次播放。
    /// </summary>
    public void Play(string[] lines)
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(ShowLines(lines));
    }

    public IEnumerator ShowLines(string[] lines)
    {
        // 进入本轮前，终止其它协程并复位
        if (currentRoutine != null && currentRoutine != null)
            StopCoroutine(currentRoutine);
        SafeStopAll();

        ShowInstant();
        isTyping = false;
        text.text = "";
        text.maxVisibleCharacters = 0;

        foreach (var raw in lines)
        {
            var line = raw ?? string.Empty;

            if (typeSpeed <= 0f)
            {
                // 瞬显路径：一次性写入+显示
                text.SetText(line);
                text.ForceMeshUpdate();
                text.maxVisibleCharacters = line.Length;
            }
            else
            {
                // 打字机：互斥保障
                isTyping = true;
                yield return StartCoroutine(TypeLine(line));
                isTyping = false;
            }

            // —— 等待用户推进到下一句 —— //
            // 1) 防抖：如果上一段是“按E跳过打字”结束的，此时E仍然按着，先等松开
            yield return new WaitWhile(() => Input.GetKey(advanceKey));
            // 2) 正常等待下一次按下
            yield return new WaitUntil(() => Input.GetKeyDown(advanceKey));
            // 3) 防抖：按下后再等松开，避免直接触发下一句
            yield return new WaitWhile(() => Input.GetKey(advanceKey));
        }

        HideInstant();
        currentRoutine = null;
    }

    IEnumerator TypeLine(string line)
    {
        // 先把完整真文写入，再通过 maxVisibleCharacters 控制可见数量（TMP 更稳）
        text.SetText(line);
        text.ForceMeshUpdate();
        int total = text.textInfo.characterCount;
        if (total <= 0) total = line.Length;

        text.maxVisibleCharacters = 0;

        for (int i = 0; i <= total; i++)
        {
            // 打字过程中按E：立刻显示整句并退出
            if (Input.GetKeyDown(advanceKey))
            {
                text.maxVisibleCharacters = total;
                // 等待松开，避免“按住E”直接跳过下一步等待
                yield return new WaitWhile(() => Input.GetKey(advanceKey));
                yield break;
            }

            text.maxVisibleCharacters = i;
            if (typeSpeed > 0f)
                yield return new WaitForSeconds(typeSpeed);
            else
                yield return null; // 理论不会走到，但留作兜底
        }
    }

    // —— 小工具 —— //
    private void SafeStopAll()
    {
        // 保险：若别的地方误起了协程，也统一停掉
        StopAllCoroutines();
        currentRoutine = null;
        isTyping = false;
    }

    private void ShowInstant()
    {
        if (!group) return;
        group.alpha = 1f;
        group.blocksRaycasts = true;
        group.interactable = true;
    }

    private void HideInstant()
    {
        if (!group) return;
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;
    }
}
