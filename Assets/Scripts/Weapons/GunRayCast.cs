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
    public float range = 5000f;     // 射程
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
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // 画一条很长的可视化射线（Game 里看不到，但 Scene 视图能看到）
        Debug.DrawRay(ray.origin, ray.direction * 10000f, Color.cyan, 1f);

        // 关键：Mathf.Infinity + ~0(所有层) + Collide(命中触发器)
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

        // 你原来的画线逻辑保持不变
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
}
