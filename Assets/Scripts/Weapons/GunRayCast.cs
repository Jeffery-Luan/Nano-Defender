//Weapons\GunRayCast.cs
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(AudioSource))]   // ✅ 自动添加音频组件
public class GunRayCast : MonoBehaviour
{
    [Header("References")]
    public Camera fpsCam;          // 拖 Main Camera
    public Transform firePoint;    // 拖 FirePoint (枪口)
    private LineRenderer lineRenderer;
    private AudioSource audioSource; // ✅ 音频播放器

    [Header("Gun Settings")]
    public float range = 5000f;     // 射程
    public float damage = 20f;      // 伤害
    public float fireRate = 0.1f;   // 开火间隔
    public float lineDuration = 0.5f; // 弹道显示时间

    [Header("Audio Settings")]
    public AudioClip fireSound;     // ✅ 枪声音效
    [Range(0.8f, 1.2f)] public float pitchRandomness = 0.1f; // 随机音调变化（自然感）

    private float nextFireTime = 0f;
    private float baseFireRate;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>(); // ✅ 获取音频组件
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;

        baseFireRate = fireRate;   // 记录原始射速

        // 线宽
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.02f;

        // 确保有材质
        if (lineRenderer.material == null)
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = Color.yellow;
            lineRenderer.endColor = Color.yellow;
        }

        // 自动绑定相机
        if (fpsCam == null)
            fpsCam = Camera.main;

        // ✅ 关闭自动播放
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // 暂停时不射击
        
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        // ✅ 播放枪声音效
        if (fireSound != null)
        {
            audioSource.pitch = Random.Range(1f - pitchRandomness, 1f + pitchRandomness);
            audioSource.PlayOneShot(fireSound);
        }

        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * 10000f, Color.cyan, 1f);

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Collide))
        {
            Debug.Log($"Hit: {hit.collider.name} (layer={LayerMask.LayerToName(hit.collider.gameObject.layer)})");

            var hp = hit.collider.GetComponentInParent<Health>();
            if (hp != null) hp.TakeDamage((int)damage);
        }
        else
        {
            Debug.Log("Raycast: no hit");
        }

        StartCoroutine(ShowLine(firePoint.position,
            ray.origin + ray.direction * (hit.collider ? hit.distance : 50f)));
    }

    IEnumerator ShowLine(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;

        yield return new WaitForSeconds(lineDuration);

        lineRenderer.enabled = false;
    }

    // 新增：永久修改射速（保护下限，避免过小导致近似连发）
    public void SetFireRate(float newRate)
    {
        fireRate = Mathf.Max(0.01f, newRate);
    }

    // （可选）恢复原始射速
    public void ResetFireRate()
    {
        fireRate = baseFireRate;
    }

    // 新增：限时射速 Buff
    public void ApplyFireRateBuff(float newRate, float duration)
    {
        StopAllCoroutines(); // 取消可能的旧 Buff
        StartCoroutine(FireRateBuffRoutine(newRate, duration));
    }

    private IEnumerator FireRateBuffRoutine(float newRate, float duration)
    {
        float originalRate = fireRate;
        fireRate = Mathf.Max(0.01f, newRate);
        Debug.Log($"[GunRayCast] Fire rate boosted to {fireRate} for {duration} seconds!");

        yield return new WaitForSeconds(duration);

        fireRate = originalRate;
        Debug.Log($"[GunRayCast] Fire rate restored to {fireRate}");
    }

}
