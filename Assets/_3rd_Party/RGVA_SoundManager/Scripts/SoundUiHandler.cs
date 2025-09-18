using UnityEngine;
using Sirenix.OdinInspector;
using RGVA;
using UnityEngine.UI;
using RGVA.Sound;

public class SoundUiHandler : MonoBehaviour
{
    [BoxGroup("References"), SerializeField, ReadOnly] private Toggle m_MusicToggle;
    [BoxGroup("References"), SerializeField, ReadOnly] private Toggle m_SoundToggle;

    private SoundManager m_SoundManager => SoundManager.Instance;

    [Button]
    private void SetRef()
    {
        m_MusicToggle = transform.FindDeepChild<Toggle>("Music_Toggle");
        m_SoundToggle = transform.FindDeepChild<Toggle>("Sound_Toggle");
    }

    private void Start()
    {
        m_MusicToggle.isOn = !m_SoundManager.IsBgmMuted;
        m_SoundToggle.isOn = !m_SoundManager.IsSfxMuted;
        m_MusicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        m_SoundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
    }

    private void OnSoundToggleChanged(bool value)
    {
        m_SoundManager.MuteSFX(!value);
    }

    private void OnMusicToggleChanged(bool value)
    {
        m_SoundManager.MuteBGM(!value);
    }
}
