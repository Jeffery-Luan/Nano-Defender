// Weapons\Bullet.cs
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 0.005f;   // 子弹存在时间
    public int damage = 20;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        var health = collision.collider.GetComponentInParent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }
        Destroy(gameObject);
    }

}


