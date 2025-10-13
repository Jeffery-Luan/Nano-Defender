using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class GunRayCast : MonoBehaviour
{
    [Header("References")]
    public Camera fpsCam;          // 拖 Main Camera
    public Transform firePoint;    // 拖 FirePoint (枪口)
    private LineRenderer lineRenderer;

    [Header("Gun Settings")]
    public float range = 100f;     // 射程
    public float damage = 20f;     // 伤害（可以传给敌人）
    public float fireRate = 0.1f;  // 开火间隔
    public float lineDuration = 0.05f; // 弹道显示时间

    private float nextFireTime = 0f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;

        // 线宽
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.02f;

        // 确保有材质（避免紫色）
        if (lineRenderer.material == null)
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = Color.yellow;
            lineRenderer.endColor = Color.yellow;
        }

        // 自动绑定相机（如果没手动赋值）
        if (fpsCam == null)
        {
            fpsCam = Camera.main;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // 游戏暂停或在开始菜单 → 不允许射击
        
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        // 从屏幕中心发射射线
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit, range))
        {
            targetPoint = hit.point;
            Debug.Log("Hit: " + hit.collider.name);

            // 统一使用 Health 脚本
            Health health = hit.collider.GetComponent<Health>();
            if (health != null)
            {
                health.TakeDamage((int)damage);
            }
        }
        else
        {
            targetPoint = ray.origin + ray.direction * range;
        }

        // 画线：枪口到目标点
        StartCoroutine(ShowLine(firePoint.position, targetPoint));
    }

    IEnumerator ShowLine(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;

        yield return new WaitForSeconds(lineDuration);

        lineRenderer.enabled = false;
    }
}
