using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider))]
public class InteractToVictory : MonoBehaviour
{
    public KeyCode key = KeyCode.E;
    public TextMeshProUGUI prompt;                   // 可选：提示文字
    [TextArea] public string promptText = "Press [E] to complete the mission.";

    private bool inRange = false;

    void Reset()
    {
        // 自动把 Collider 设为触发器
        var c = GetComponent<Collider>();
        c.isTrigger = true;
    }

    void Start()
    {
        if (prompt)
        {
            prompt.text = promptText;
            prompt.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        inRange = true;
        if (prompt) { prompt.text = promptText; prompt.gameObject.SetActive(true); }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        inRange = false;
        if (prompt) prompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!inRange) return;

        if (Input.GetKeyDown(key))
        {
#if UNITY_2023_1_OR_NEWER
            var ui = Object.FindFirstObjectByType<UIManager>();
#else
            var ui = Object.FindObjectOfType<UIManager>();
#endif
            if (ui) ui.Victory();          // 直接切到胜利界面
            else   Debug.LogWarning("UIManager not found in scene.");
        }
    }
}
