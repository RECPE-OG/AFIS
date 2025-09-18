using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;
using DG.Tweening;
using RGVA;

namespace FingerprintIdentification
{
    public class InputModeButton : MonoBehaviour
    {
        // public properties
        public eInputModes InputMode;

        [Header("References")]
        [SerializeField, ReadOnly] private Toggle m_Toggle;
        [SerializeField, ReadOnly] private Image m_HoverBorder;

        [Button]
        private void SetRef()
        {
            m_Toggle = GetComponent<Toggle>();
            m_HoverBorder = transform.FindDeepChild<Image>( "OnHoverFrame" );
        }

        private void OnEnable()
        {
            m_Toggle.onValueChanged.AddListener(OnValueChanged);
        }

        private void OnDisable()
        {  
            m_Toggle.onValueChanged.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged(bool i_flag)
        {
            if (m_Toggle.isOn)
            {
                PlayerInputManager.Instance.SetInputMode(InputMode);

                RGVA.Sound.SoundManager.Instance.PlayButtonFx();
            }
        }
    }
}

