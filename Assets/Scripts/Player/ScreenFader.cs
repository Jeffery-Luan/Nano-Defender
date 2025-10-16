// Assets\Scripts\Player\ScreenFader.cs
using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public CanvasGroup group;   // 绑定CanvasGroup
    public float defaultDuration = 0.4f;

    void Reset()
    {
        group = GetComponent<CanvasGroup>();
        if (group) { group.alpha = 1f; }
    }

    public IEnumerator FadeOut(float duration = -1f)
    {
        if (duration < 0) duration = defaultDuration;
        group.blocksRaycasts = true;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(0f, 1f, t / duration);
            yield return null;
        }
        group.alpha = 1f;
    }

    public IEnumerator FadeIn(float duration = -1f)
    {
        if (duration < 0) duration = defaultDuration;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(1f, 0f, t / duration);
            yield return null;
        }
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }
}
