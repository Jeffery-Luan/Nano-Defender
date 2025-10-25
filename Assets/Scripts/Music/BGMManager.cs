using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("Playlist (drag your 4 tracks here in order)")]
    public List<AudioClip> playlist = new List<AudioClip>(); // 0..3

    [Header("Settings")]
    [Range(0f, 1f)] public float masterVolume = 0.7f;
    [Tooltip("Crossfade time in seconds")]
    public float defaultFadeSeconds = 1.5f;
    public bool playOnAwakeFirstTrack = false;  // 若希望一启动就播第0首

    // 双 AudioSource 交叉淡入
    private AudioSource _a;
    private AudioSource _b;
    private AudioSource _active;   // 当前在播
    private int _currentIndex = -1;
    private bool _isFading = false;
    private bool _unlocked = false; // WebGL/移动端首次交互后解锁音频播放

    void Awake()
    {
        // 单例 & 常驻
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 创建双路 AudioSource
        _a = gameObject.AddComponent<AudioSource>();
        _b = gameObject.AddComponent<AudioSource>();
        foreach (var src in new[] { _a, _b })
        {
            src.loop = true;
            src.playOnAwake = false;
            src.volume = 0f;
        }
        _active = _a;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        if (playOnAwakeFirstTrack && playlist.Count > 0)
        {
            // 某些平台（WebGL/移动）需要用户交互才能播放。可在首次点击时调用 UnlockAudio()
            TryPlayIndex(0, 0f); 
        }
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // —— 场景加载时：若场景内挂了 SceneMusicBinder 则会调用 PlayIndex；这里留空即可 ——
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

    // WebGL/移动端：在按钮/任意点击事件里调用一次，确保可播放
    public void UnlockAudio()
    {
        _unlocked = true;
        // 如果当前已指定曲目但未播放，可在此恢复
        if (_active.clip != null && !_active.isPlaying)
        {
            _active.Play();
            _active.volume = masterVolume;
        }
    }

    public void SetMute(bool mute)
    {
        _a.mute = mute;
        _b.mute = mute;
    }

    public void SetVolume(float vol)
    {
        masterVolume = Mathf.Clamp01(vol);
        // 立刻应用到当前 active 源上（淡入淡出时由协程控制）
        if (!_isFading && _active != null) _active.volume = masterVolume;
    }

    public int GetCurrentIndex() => _currentIndex;

    // —— 播放列表按索引播放 ——
    public void PlayIndex(int index, float fadeSeconds = -1f)
    {
        if (index < 0 || index >= playlist.Count) return;
        TryPlay(playlist[index], index, fadeSeconds);
    }

    public void PlayNext(float fadeSeconds = -1f)
    {
        if (playlist.Count == 0) return;
        int next = (_currentIndex + 1 + playlist.Count) % playlist.Count;
        PlayIndex(next, fadeSeconds);
    }

    public void PlayClip(AudioClip clip, float fadeSeconds = -1f)
    {
        TryPlay(clip, -1, fadeSeconds);
    }

    public void StopMusic(float fadeSeconds = -1f)
    {
        float dur = (fadeSeconds < 0f) ? defaultFadeSeconds : fadeSeconds;
        StartCoroutine(FadeOutBothThenStop(dur));
        _currentIndex = -1;
    }

    private void TryPlayIndex(int index, float fadeSeconds)
    {
        if (index < 0 || index >= playlist.Count) return;
        TryPlay(playlist[index], index, fadeSeconds);
    }

    private void TryPlay(AudioClip clip, int newIndex, float fadeSeconds)
    {
        if (clip == null) return;
        // 同曲目则不重复切换
        if (_active.clip == clip && _active.isPlaying) 
        {
            _currentIndex = newIndex;
            return;
        }

        float dur = (fadeSeconds < 0f) ? defaultFadeSeconds : fadeSeconds;
        StartCoroutine(CrossfadeTo(clip, newIndex, dur));
    }

    private IEnumerator CrossfadeTo(AudioClip nextClip, int newIndex, float dur)
    {
        if (_isFading) yield break;
        _isFading = true;

        AudioSource prev = _active;
        AudioSource next = (prev == _a) ? _b : _a;

        next.clip = nextClip;
        next.volume = 0f;

        // 一些平台需要先解锁才能播放
        if (_unlocked || Application.isEditor) next.Play();

        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime; // 不受Time.timeScale影响
            float k = (dur <= 0f) ? 1f : Mathf.Clamp01(t / dur);
            next.volume = masterVolume * k;
            prev.volume = masterVolume * (1f - k);
            yield return null;
        }

        // 切换完成
        prev.Stop();
        prev.volume = 0f;

        _active = next;
        _active.volume = masterVolume;
        _currentIndex = newIndex;

        _isFading = false;
    }

    private IEnumerator FadeOutBothThenStop(float dur)
    {
        float startA = _a.volume;
        float startB = _b.volume;
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = (dur <= 0f) ? 1f : Mathf.Clamp01(t / dur);
            _a.volume = Mathf.Lerp(startA, 0f, k);
            _b.volume = Mathf.Lerp(startB, 0f, k);
            yield return null;
        }
        _a.Stop(); _b.Stop();
        _a.volume = 0f; _b.volume = 0f;
    }
}
