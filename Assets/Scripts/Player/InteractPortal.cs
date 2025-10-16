// Assets\Scripts\Player\InteractPortal.cs
using UnityEngine;

public class InteractPortal : MonoBehaviour
{
    public Transform player;        // PlayerCapsule/含CharacterController
    public SpawnPoint targetSpawn;  // 章节二的起点
    public KeyCode useKey = KeyCode.E;

    bool _canUse = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.transform == player) _canUse = true;
    }
    void OnTriggerExit(Collider other)
    {
        if (other.transform == player) _canUse = false;
    }

    void Update()
    {
        if (_canUse && Input.GetKeyDown(useKey))
        {
            TransitionManager.I.FadeOutIn(() =>
            {
                TeleportPlayerTo(targetSpawn.transform);
            });
        }
    }

    void TeleportPlayerTo(Transform t)
    {
        if (!t) return;
        var cc = player.GetComponent<CharacterController>();
        if (cc) { cc.enabled = false; }
        player.SetPositionAndRotation(t.position, t.rotation);
        if (cc) { cc.enabled = true; }
    }
}
