using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;   // 拖入子弹 Prefab
    public Transform firePoint;       // 拖入开火点
    public float bulletSpeed = 20f;
    public float fireRate = 0.2f;     // 每秒 5 发
    private float nextFireTime = 0f;

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            Debug.Log("Mouse Left Detected");
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // 生成子弹并稍微偏移，避免碰到自己
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position + firePoint.forward * 0.7f,
            Quaternion.LookRotation(firePoint.forward)
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = firePoint.forward * bulletSpeed;

        Debug.Log("Bullet fired at " + rb.linearVelocity);
    }
}
