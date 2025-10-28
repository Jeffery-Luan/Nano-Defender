// Assets\Scripts\Player\InteractionTrigger.cs
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class InteractionTrigger : MonoBehaviour
{
    [Header("基础")]
    public string promptText = "Press E to interact";
    public KeyCode interactKey = KeyCode.E;
    public bool useOnce = true;

    [Header("可选：剧情（Timeline 或 简单对话）")]
    public PlayableDirector timeline;             
    public DialogueUI dialogueUI;                 
    [TextArea] public string[] dialogueLines;     

    [Header("可选：回血")]
    public int healAmount = 0;                    // ★ 改为 int

    [Header("可选：同场景传送")]
    public Transform teleportTarget;              

    [Header("可选：切换关卡")]
    public string nextSceneName;                  

    [Header("可选：转场淡入淡出")]
    public ScreenFader fader;
    public float fadeDuration = 0.35f;
    
    [Header("可选：射速修改（永久）")]
    public bool changeFireRate = false;
    public float newFireRate = 6f;

    [Header("UI 提示")]
    public InteractUI interactUI;                 

    bool _inside;
    bool _used;

    void Reset()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (_used && useOnce) return;
        if (!other.CompareTag("Player")) return;

        _inside = true;
        interactUI?.Show();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _inside = false;
        interactUI?.Hide();
    }

    void Update()
    {
        if (_inside && !_used && Input.GetKeyDown(interactKey))
        {
            StartCoroutine(DoSequence());
        }
    }

    IEnumerator DoSequence()
    {
        _used = useOnce;

        interactUI?.Hide();

        // 1) 剧情
        if (timeline != null)
        {
            timeline.Play();
            while (timeline.state == PlayState.Playing) yield return null;
        }
        else if (dialogueUI != null && dialogueLines != null && dialogueLines.Length > 0)
        {
            yield return StartCoroutine(dialogueUI.ShowLines(dialogueLines));
        }

        // 2) 回血（使用 Health 组件）
        if (healAmount > 0)
        {
            var playerTf = FindPlayer();
            if (playerTf != null)
            {
                var hp = playerTf.GetComponent<Health>();   // ★ 使用 Health
                if (hp != null) hp.Heal(healAmount);        // ★ 调用 Heal（下一步会添加）
            }
        }

        // 3) 同场景传送
        if (teleportTarget != null)
        {
            var player = FindPlayer();
            if (player != null)
            {
                yield return StartCoroutine(SafeTeleport(player, teleportTarget.position, teleportTarget.rotation));
            }
        }

        // Change FireRate Buff 5 sec
        if (changeFireRate)
        {
            var player = FindPlayer();
            if (player)
            {
                var gun = player.GetComponentInChildren<GunRayCast>();
                if (gun)
                {
                    float duration = 5f;  // Buff 持续 5 秒
                    gun.ApplyFireRateBuff(newFireRate, duration);
                }
            }
        }


        

        // 4) 切关
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            if (fader) yield return fader.FadeOut(fadeDuration);
            yield return SceneManager.LoadSceneAsync(nextSceneName);
            yield break;
        }

        if (fader) yield return fader.FadeIn(fadeDuration);
    }

    Transform FindPlayer()
    {
        var go = GameObject.FindGameObjectWithTag("Player");
        return go ? go.transform : null;
    }

    IEnumerator SafeTeleport(Transform player, Vector3 pos, Quaternion rot)
    {
        // 统一传送根节点，避免父子层级偏移
        while (player.parent != null) player = player.parent;

        var cc = player.GetComponent<CharacterController>();
        var rb = player.GetComponent<Rigidbody>();

        // 淡出
        if (fader) yield return fader.FadeOut(fadeDuration);

        if (cc)
        {
            cc.enabled = false;
            player.SetPositionAndRotation(pos, rot);
            cc.enabled = true;
        }
        else if (rb)
        {
            rb.isKinematic = true;               // 避免瞬间碰撞反弹
            rb.position = pos;
            rb.rotation = rot;
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = false;
        }
        else
        {
            player.SetPositionAndRotation(pos, rot);
        }

        // 淡入
        if (fader) yield return fader.FadeIn(fadeDuration);
    }

}
