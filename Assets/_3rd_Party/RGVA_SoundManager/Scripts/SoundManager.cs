using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;
using Sirenix.OdinInspector;

namespace RGVA.Sound 
{
    public class SoundManager : Singleton<SoundManager>
    {
        [BoxGroup("Settings"), SerializeField] private bool m_PlayBgmOnAwake;
        [BoxGroup("Settings"), SerializeField, Range(0, 1), OnValueChanged(nameof(OnChangeVolume))] private float m_BgmVolume = 0.6f;
        [BoxGroup("Settings"), SerializeField, Range(0, 1), OnValueChanged(nameof(OnChangeVolume))] private float m_SfxVolume = 0.8f;


        [BoxGroup("Assets"), SerializeField] private AudioClip m_BgmAudioClip;
        [BoxGroup("Assets"), SerializeField] private AudioClip m_ButtonAudioClip;
        [BoxGroup("Assets"), SerializeField] private AudioClip[] m_SfxAudioClips;

        [BoxGroup("References"), SerializeField] private AudioSource m_Bgm;
        [BoxGroup("References"), SerializeField] private AudioSource m_ButtonSFX;
        [BoxGroup("References"), SerializeField] private AudioSource m_SoundFX;

        public bool IsBgmMuted { get; private set; }
        public bool IsSfxMuted { get; private set; }

        private const string BGM = "BGM";
        private const string SFX = "SFX";

        protected override void OnAwakeEvent()
        {
            base.OnAwakeEvent();
            VolumeBGM(m_BgmVolume);
            VolumeSFX(m_SfxVolume);

            m_Bgm.clip = m_BgmAudioClip;
            if (PlayerPrefs.HasKey(BGM))
            {
                IsBgmMuted = PlayerPrefs.GetInt(BGM) != 0;
                IsSfxMuted = PlayerPrefs.GetInt(SFX) != 0;
            }
            else
            {
                PlayerPrefs.GetInt(BGM, 0);
                PlayerPrefs.GetInt(SFX, 0);
            }
            MuteBGM(IsBgmMuted);
            MuteSFX(IsSfxMuted);

            if (m_PlayBgmOnAwake)
            {
                PlayBGM();
            }
        }

        private void OnChangeVolume()
        {
            VolumeBGM(m_BgmVolume);
            VolumeSFX(m_SfxVolume);
        }

        [BoxGroup("Debug Buttons"), Button]
        public void PlayBGM()
        {
            m_Bgm.Play();
        }

        [BoxGroup("Debug Buttons"), Button]
        public void PlayButtonFx()
        {
            if (m_ButtonSFX.isPlaying)
                m_ButtonSFX.Stop();

            m_ButtonSFX.PlayOneShot(m_ButtonAudioClip);
        }

        public void PlaySFX(int index)
        {
            if (index > 0 && index < m_SfxAudioClips.Length)
                PlaySFX(m_SfxAudioClips[index]);
            else
                Debug.LogError("Cannot Play SFX: Missing Clip");
        }

        [BoxGroup("Debug Buttons"), Button]
        public void PlaySFX(AudioClip audioClip)
        {
            if (m_SoundFX.isPlaying)
                m_SoundFX.Stop();

            m_SoundFX.PlayOneShot(audioClip);
        }

        public void MuteBGM(bool enabled = true)
        {
            m_Bgm.mute = enabled;
            IsBgmMuted = enabled;
            IsBgmMuted = PlayerPrefs.GetInt(BGM) != 0;
        }

        public void MuteSFX(bool enabled = true)
        {
            m_SoundFX.mute = enabled;
            m_ButtonSFX.mute = enabled;
            IsSfxMuted = enabled;
            IsSfxMuted = PlayerPrefs.GetInt(SFX) != 0;
        }

        public void VolumeBGM(float value)
        {
            m_BgmVolume = value;
            m_Bgm.volume = value;
        }

        public void VolumeSFX(float value)
        {
            m_SfxVolume = value;
            m_SoundFX.volume = value;
            m_ButtonSFX.volume = value;
        }
    }
}



