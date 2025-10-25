using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 大地图音乐调度器：管理活跃区域，选出最高优先级并驱动 BGMManager 切曲。
/// </summary>
[DisallowMultipleComponent]
public class MusicZoneDirector : MonoBehaviour
{
    public static MusicZoneDirector Instance { get; private set; }

    [Header("Indexes map to BGMManager.playlist: 0=start, 1=shoot, 2=boss, 3=success")]
    [Tooltip("进入/离开时的默认淡入淡出时长")]
    public float defaultFadeSeconds = 1.2f;

    [Header("Debounce / Hysteresis")]
    [Tooltip("两次切换之间的最短间隔，避免边界来回抖动")]
    public float minSwitchInterval = 1.0f;
    [Tooltip("离开一个区域后保留其优先权的时间（秒），可减少边界抖动")]
    public float lingerSeconds = 0.5f;

    private readonly HashSet<MusicZone> _activeZones = new HashSet<MusicZone>();
    private float _lastSwitchTime = -999f;
    private MusicZone _currentZone;
    private int _currentIndex = -1;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Activate(MusicZone zone)
    {
        if (zone == null) return;
        _activeZones.Add(zone);
        Evaluate("enter");
    }

    public void Deactivate(MusicZone zone)
    {
        if (zone == null) return;
        // 延迟移除：减少边界抖动
        if (isActiveAndEnabled) StartCoroutine(_RemoveAfter(zone, lingerSeconds));
        else _activeZones.Remove(zone);
    }

    private System.Collections.IEnumerator _RemoveAfter(MusicZone zone, float delay)
    {
        yield return new WaitForSeconds(delay);
        _activeZones.Remove(zone);
        Evaluate("exit");
    }

    /// <summary>外部事件（如战斗/胜利）也可以调用强制切歌。</summary>
    public void ForcePlayIndex(int index, float fadeSeconds = -1f)
    {
        if (BGMManager.Instance == null) return;
        if (index == _currentIndex) return;

        if (Time.unscaledTime - _lastSwitchTime < minSwitchInterval) return;

        _currentZone = null; // 进入事件驱动的“无区域状态”
        _currentIndex = index;
        _lastSwitchTime = Time.unscaledTime;
        BGMManager.Instance.PlayIndex(index, fadeSeconds < 0 ? defaultFadeSeconds : fadeSeconds);
    }

    /// <summary>把曲目权交还给区域系统（例如战斗结束）。</summary>
    public void ReleaseForce()
    {
        Evaluate("release");
    }

    // 根据当前活跃区域列表，选择优先级最高的 zone
    private void Evaluate(string reason)
    {
        if (BGMManager.Instance == null) return;

        // 若处于“事件强制曲目”状态（_currentZone == null 但 _currentIndex 已由 ForcePlay 设置），
        // 则忽略区域评估，直到 ReleaseForce()
        if (_currentZone == null && _currentIndex >= 0 && reason != "release") return;

        // 选出最高优先级（priority 数字越大越高）
        var top = _activeZones
            .Where(z => z != null && z.enabled && z.isActiveAndEnabled)
            .OrderByDescending(z => z.priority)
            .ThenByDescending(z => z.enterTime) // 最近进入的区域稍微占优
            .FirstOrDefault();

        if (top == _currentZone) return; // 没变就不切

        if (Time.unscaledTime - _lastSwitchTime < minSwitchInterval) return;

        _currentZone = top;
        int targetIndex = top ? top.trackIndex : -1;

        if (targetIndex >= 0 && targetIndex != _currentIndex)
        {
            _currentIndex = targetIndex;
            _lastSwitchTime = Time.unscaledTime;
            float fade = top ? top.fadeSeconds : defaultFadeSeconds;
            BGMManager.Instance.PlayIndex(targetIndex, fade);
        }
    }
}
