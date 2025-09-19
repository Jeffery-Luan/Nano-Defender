using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 3f;   // 子弹存在时间
    public int damage = 10;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 敌人被击中时处理逻辑（后面加 Enemy 脚本）
            Debug.Log("Enemy Hit! -" + damage + " HP");
        }
        Destroy(gameObject);
    }
}
