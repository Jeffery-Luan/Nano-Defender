using UnityEngine;

public class SpawnPoint2 : MonoBehaviour
{
    public string id = "Chapter2"; // 唯一ID（可不改）
#if UNITY_EDITOR
    void OnDrawGizmos() { Gizmos.color = Color.cyan; Gizmos.DrawWireSphere(transform.position, 0.3f); }
#endif
}
