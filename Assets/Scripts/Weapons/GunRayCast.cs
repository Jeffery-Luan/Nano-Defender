// Weapons/GunRayCast.cs
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(AudioSource))]
public class GunRayCast : MonoBehaviour
{
    [Header("References")]
    public Camera fpsCam;              // 拖 Main Camera（若为空自动 Camera.main）
    public Transform firePoint;        // 拖 FirePoint (枪口)
    private LineRenderer lineRenderer;
    private AudioSource audioSource;

    [Header("Gun Settings")]
    public float range = 5000f;        // 射程
    public float damage = 20f;         // 伤害
    public float fireRate = 0.10f;     // 开火间隔（秒），越小射得越快
    public float lineDuration = 0.08f; // 弹道显示时间（建议短一点，便于观察射速变化）

    [Header("Audio Settings")]
    public AudioClip fireSound;        // 枪声音效
    [Range(0.8f, 1.2f)] public float pitchRandomness = 0.1f;

    // ---- 内部状态 ----
    private float nextFireTime = 0f;
    private float baseFireRate;
    private float baseFOV;
    private Color normalStartColor, normalEndColor;
    private bool isBuffed = false;
    private Coroutine buffCo;          // 只停止 Buff 协程，不影响其它协程（如 ShowLine）

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        audioSource  = GetComponent<AudioSource>();

        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;

        // 线材质/颜色兜底
        if (lineRenderer.material == null)
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));

        if (lineRenderer.startColor == default) lineRenderer.startColor = Color.yellow;
        if (lineRenderer.endColor   == default) lineRenderer.endColor   = Color.yellow;

        normalStartColor = lineRenderer.startColor;
        normalEndColor   = lineRenderer.endColor;

        // 相机/FOV 兜底
        if (!fpsCam) fpsCam = Camera.main;
        baseFOV = fpsCam ? fpsCam.fieldOfView : 60f;

        baseFireRate = fireRate;

        // 线宽可按需保留
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth   = 0.02f;

        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        // 开火音效
        if (fireSound)
        {
            audioSource.pitch = Random.Range(1f - pitchRandomness, 1f + pitchRandomness);
            audioSource.PlayOneShot(fireSound);
        }

        // 视口中心射线
        if (!fpsCam) fpsCam = Camera.main;
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * 10000f, Color.cyan, 1f);

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Collide))
        {
            var hp = hit.collider.GetComponentInParent<Health>();
            if (hp != null) hp.TakeDamage((int)damage);
            StartCoroutine(ShowLine(firePoint.position, hit.point));
        }
        else
        {
            // 未命中，画一段固定长度可视线
            StartCoroutine(ShowLine(firePoint.position, ray.origin + ray.direction * 50f));
        }
    }

    IEnumerator ShowLine(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;
        yield return new WaitForSeconds(lineDuration);
        lineRenderer.enabled = false;
    }

    // 永久修改射速（保护下限，避免接近 0 导致近似连发/卡顿）
    public void SetFireRate(float newRate)
    {
        fireRate = Mathf.Max(0.01f, newRate);
    }

    // 恢复原始射速
    public void ResetFireRate()
    {
        fireRate = baseFireRate;
    }

    // ===== 限时射速 Buff（对外接口）=====
    public void ApplyFireRateBuff(float newRate, float duration)
    {
        if (buffCo != null) StopCoroutine(buffCo);
        buffCo = StartCoroutine(BuffRoutine(newRate, duration));
    }

    // ===== Buff 协程：只影响自身，不打断其它协程 =====
    private IEnumerator BuffRoutine(float newRate, float duration)
    {
        isBuffed = true;

        float oldRate = fireRate;
        float oldFOV  = baseFOV;

        // 1) 射速提升（越小越快）
        fireRate = Mathf.Max(0.01f, newRate);

        // 2) 视觉：弹道偏热、FOV +10
        if (lineRenderer)
        {
            lineRenderer.startColor = Color.Lerp(Color.yellow, Color.red, 0.6f); // 橙红
            lineRenderer.endColor   = Color.yellow;
        }
        if (fpsCam)
        {
            baseFOV = fpsCam.fieldOfView;      // 以当前为基准，避免叠加误差
            fpsCam.fieldOfView = baseFOV + 10f;
        }

        // 3) 可选：屏幕橙色遮罩（存在就触发，不存在也不报错）
        var buffFx = FindObjectOfType<BuffVignette>();
        if (buffFx) buffFx.ShowFor(duration);

        // 4) （可选）音效：在此播放一次“能量注入”/“过载”音
        // if (audioSource && speedBoostClip) audioSource.PlayOneShot(speedBoostClip);

        yield return new WaitForSeconds(duration);

        // 还原
        fireRate = oldRate;

        if (lineRenderer)
        {
            lineRenderer.startColor = normalStartColor;
            lineRenderer.endColor   = normalEndColor;
        }
        if (fpsCam)
        {
            fpsCam.fieldOfView = baseFOV;      // 还原
        }
        baseFOV = oldFOV;

        isBuffed = false;
        buffCo = null;
    }
}
