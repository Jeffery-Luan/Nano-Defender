// SpawnOnLoad.cs
using UnityEngine;

public class SpawnOnLoad : MonoBehaviour
{
    public string spawnObjectName = "Spawn_Main"; // 主地图里的出生点物体名

    void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var spawn  = GameObject.Find(spawnObjectName);

        if (!player || !spawn) return;

        var t = player.transform;
        while (t.parent != null) t = t.parent; // 传送根

        var cc = t.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        t.SetPositionAndRotation(spawn.transform.position, spawn.transform.rotation);

        if (cc) cc.enabled = true;
    }
}
