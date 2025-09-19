using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 3f;   // 子弹存在时间
    public int damage = 20;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
