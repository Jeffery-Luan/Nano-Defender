using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BuffVignette : MonoBehaviour
{
    public Image img;
    [Range(0f,1f)] public float maxAlpha = 0.35f;
    public float fadeIn = 0.1f, fadeOut = 0.3f;

    void Reset()
    {
        img = GetComponent<Image>();
        if (img) img.color = new Color(1f, 0.8f, 0f, 0f);
    }

    public void ShowFor(float duration)
    {
        StopAllCoroutines();
        StartCoroutine(Run(duration));
    }

    IEnumerator Run(float duration)
    {
        if (!img) yield break;

        // 渐显
        float t = 0f;
        while (t < fadeIn)
        {
            t += Time.deltaTime;
            SetA(Mathf.Lerp(0f, maxAlpha, t / fadeIn));
            yield return null;
        }
        SetA(maxAlpha);

        // 保持（轻微脉动可选）
        float hold = Mathf.Max(0f, duration - fadeIn - fadeOut);
        float pulse = 0f;
        while (hold > 0f)
        {
            hold -= Time.deltaTime;
            pulse += Time.deltaTime * 6f; // 脉动速度
            float a = maxAlpha * (0.9f + 0.1f * Mathf.Sin(pulse));
            SetA(a);
            yield return null;
        }

        // 渐隐
        t = 0f;
        while (t < fadeOut)
        {
            t += Time.deltaTime;
            SetA(Mathf.Lerp(maxAlpha, 0f, t / fadeOut));
            yield return null;
        }
        SetA(0f);
    }

    void SetA(float a)
    {
        var c = img.color; c.a = a; img.color = c;
    }
}
