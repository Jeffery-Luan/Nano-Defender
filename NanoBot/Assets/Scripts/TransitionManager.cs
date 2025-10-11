using System.Collections;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager I;
    public Animator animator;     // 控制全屏黑幕的 Animator
    public float fadeOutWait = 0.25f; // 触发FadeOut后等待的缓冲（匹配动画长度）
    public float fadeInWait  = 0.25f;

    void Awake()
    {
        if (I && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public void FadeOutIn(System.Action midAction)
    {
        StartCoroutine(CoFadeOutIn(midAction));
    }

    IEnumerator CoFadeOutIn(System.Action midAction)
    {
        if (animator) animator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(fadeOutWait);

        midAction?.Invoke();

        if (animator) animator.SetTrigger("FadeIn");
        yield return new WaitForSeconds(fadeInWait);
    }
}
