using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using RGVA;

namespace FingerprintIdentification
{
    public class MessageBoxLabelChoices : MonoBehaviour
    {
        [SerializeField, ReadOnly] private ToggleGroup m_ChoicesToggleGroup;
        [SerializeField, ReadOnly] private Button m_ConfirmButton;
        [SerializeField, ReadOnly] private Button m_RemoveLabelButton;
        [SerializeField, ReadOnly] private Button m_CloseButton;
        [SerializeField, ReadOnly] private Toggle m_FirstToggle;
        [SerializeField, ReadOnly] private List<Toggle> m_Toggles;
        

        public ToggleGroup ChoicesToggleGroup { get => m_ChoicesToggleGroup; }

        [Button]
        private void SetRef()
        {
            m_ChoicesToggleGroup = transform.FindDeepChild<ToggleGroup>("Choices");
            m_ConfirmButton = transform.FindDeepChild<Button>("ConfirmButton");
            m_RemoveLabelButton = transform.FindDeepChild<Button>("RemoveLabelButton");
            m_CloseButton = transform.FindDeepChild<Button>("CloseButton");
            m_FirstToggle = transform.FindDeepChild<Toggle>("0");

            m_Toggles.AddRange( GetComponentsInChildren<Toggle>() );
        }

        private void OnEnable()
        {
            m_ConfirmButton.onClick.AddListener( GameManager.Instance.StoreLabelChoice );
            m_RemoveLabelButton.onClick.AddListener( RemoveLabel );
            m_CloseButton.onClick.AddListener( Close );
        }

        private void OnDisable()
        {
            m_ConfirmButton.onClick.RemoveAllListeners();
            m_CloseButton.onClick.RemoveAllListeners();
        }

        private void ActivateToggle()
        {

        }

        private void Close()
        {
            m_ChoicesToggleGroup.SetAllTogglesOff();
            gameObject.SetActive( false );
        }
        
        private void RemoveLabel()
        {
            m_ChoicesToggleGroup.SetAllTogglesOff();
            GameManager.Instance.StoreLabelChoice();
        }

    }
}