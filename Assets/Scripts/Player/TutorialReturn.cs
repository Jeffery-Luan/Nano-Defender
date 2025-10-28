using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TutorialExit : MonoBehaviour
{
    public UIManager uiManager;
    public bool pressEToReturn = true;
    public string prompt = "Press E to return";

    bool inside;
    bool used;                // ★ 已使用一次
    Collider col;

    void Awake() { col = GetComponent<Collider>(); }
    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !used)
        {
            inside = true;
            if (!pressEToReturn) TeleportBack();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) inside = false;
    }

    void Update()
    {
        if (used) return;     // ★ 用过就不再响应
        if (pressEToReturn && inside && Input.GetKeyDown(KeyCode.E))
            TeleportBack();
    }

    void TeleportBack()
    {
        if (used) return;
        used = true;          // ★ 标记已用
        inside = false;

        if (uiManager) uiManager.ReturnFromTutorial();

        // ★ 禁用触发器并停掉脚本（或直接 Destroy(gameObject);）
        if (col) col.enabled = false;
        enabled = false;
    }

    void OnGUI()
    {
        if (!used && pressEToReturn && inside && !string.IsNullOrEmpty(prompt))
        {
            var style = new GUIStyle(GUI.skin.label){ fontSize = 18, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(Screen.width/2f-150, Screen.height-80, 300, 30), prompt, style);
        }
    }
}
