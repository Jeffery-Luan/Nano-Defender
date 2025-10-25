using UnityEngine;

/// <summary>
/// 音乐区域：用触发器检测玩家进入/离开，向 Director 报告自己是否活跃。
/// </summary>
[RequireComponent(typeof(Collider))]
public class MusicZone : MonoBehaviour
{
    [Tooltip("使用 BGMManager.playlist 的索引（0=start,1=shoot,2=boss,3=success）")]
    public int trackIndex = 0;

    [Tooltip("区域优先级：数值越大权重越高（例如 探索=0，危险=10，战斗=20，Boss=50）")]
    public int priority = 0;

    [Tooltip("进入该区域时的淡入时长（秒）")]
    public float fadeSeconds = 1.2f;

    [Tooltip("只对带 Player 标签的对象生效")]
    public string playerTag = "Player";

    [HideInInspector] public float enterTime;

    private void Reset()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        Debug.Log($"[Zone ENTER] {name} idx={trackIndex} prio={priority}");
        enterTime = Time.unscaledTime;
        if (MusicZoneDirector.Instance != null)
            MusicZoneDirector.Instance.Activate(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        Debug.Log($"[Zone EXIT] {name} idx={trackIndex} prio={priority}");
        if (MusicZoneDirector.Instance != null)
            MusicZoneDirector.Instance.Deactivate(this);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        var col = GetComponent<Collider>();
        if (!col) return;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.15f);
        if (col is BoxCollider b)
            Gizmos.DrawCube(b.center, b.size);
        else if (col is SphereCollider s)
            Gizmos.DrawSphere(s.center, s.radius);
        else if (col is CapsuleCollider c)
            Gizmos.DrawCube(c.center, new Vector3(c.radius*2, c.height, c.radius*2));
    }
#endif
}
