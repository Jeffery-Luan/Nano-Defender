// Assets\Scripts\Player\InteractUI.cs
using UnityEngine;

public class InteractUI : MonoBehaviour
{
    public CanvasGroup group;

    void Reset() { group = GetComponent<CanvasGroup>(); Hide(); }

    public void Show() { if (group) { group.alpha = 1; group.blocksRaycasts = true; } }
    public void Hide() { if (group) { group.alpha = 0; group.blocksRaycasts = false; } }
}
