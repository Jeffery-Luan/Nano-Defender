using UnityEngine;

public class UIBGMControls : MonoBehaviour
{
    public void OnToggleMute(bool mute)
    {
        if (BGMManager.Instance != null) BGMManager.Instance.SetMute(mute);
    }

    public void OnVolumeSliderChanged(float v)
    {
        if (BGMManager.Instance != null) BGMManager.Instance.SetVolume(v);
    }

    // 移动端/WebGL：在任意按钮的 onClick 里调用一次，解锁音频播放
    public void OnUserFirstClick()
    {
        if (BGMManager.Instance != null) BGMManager.Instance.UnlockAudio();
    }

    public void OnNextTrack()
    {
        if (BGMManager.Instance != null) BGMManager.Instance.PlayNext();
    }
}
