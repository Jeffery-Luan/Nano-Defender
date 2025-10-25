using UnityEngine;

public class SceneMusicBinder : MonoBehaviour
{
    [Tooltip("Use playlist index on BGMManager. If overrideClip is set, this is ignored.")]
    public int trackIndex = 0;

    [Tooltip("Optional: directly assign a clip for this scene; this overrides trackIndex.")]
    public AudioClip overrideClip;

    [Tooltip("Fade time when entering this scene")]
    public float fadeSeconds = 1.5f;

    void Start()
    {
        if (BGMManager.Instance == null)
        {
            Debug.LogWarning("BGMManager not found in scene. Please place BGMManager prefab in the first scene.");
            return;
        }

        if (overrideClip != null)
        {
            BGMManager.Instance.PlayClip(overrideClip, fadeSeconds);
        }
        else
        {
            BGMManager.Instance.PlayIndex(trackIndex, fadeSeconds);
        }
    }
}
