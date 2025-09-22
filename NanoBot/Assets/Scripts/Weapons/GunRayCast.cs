using UnityEngine;

public class GunRaycast : MonoBehaviour
{
    public Camera fpsCam;           // 拖 Main Camera
    public Transform firePoint;     // 枪口位置
    public LineRenderer lineRenderer;
    public float range = 100f;
    public int damage = 10;
    public float fireRate = 0.1f;   // 射速 (0.1 秒一发 = 600 RPM)

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 targetPoint;

        // 从屏幕中心发射射线
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            targetPoint = hit.point;

            // 命中敌人就扣血
            Health target = hit.collider.GetComponent<Health>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
        else
        {
            // 没击中 → 指向远点
            targetPoint = ray.GetPoint(range);
        }

        // 显示弹道
        StartCoroutine(ShowBulletTrail(targetPoint));
    }

    System.Collections.IEnumerator ShowBulletTrail(Vector3 targetPoint)
    {
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, firePoint.position);
        lineRenderer.SetPosition(1, targetPoint);

        yield return new WaitForSeconds(0.05f); // 弹道显示时间
        lineRenderer.enabled = false;
    }
}
