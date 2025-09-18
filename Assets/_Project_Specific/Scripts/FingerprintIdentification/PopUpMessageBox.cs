using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FingerprintIdentification
{ 
    public class PopUpMessageBox : MonoBehaviour
    {
        public Button m_Button;
        public TextMeshProUGUI m_MessageText;
        public GameObject m_MessageBox;
        public GameObject m_Overlay;

        private void Start()
        {
            TutorialModuleManager.Instance.PopUpMessageBox = this;
        }

        private void OnEnable()
        {
            m_Button.onClick.AddListener( OnContinue );
        }

        private void OnDisable()
        {
            m_Button.onClick.RemoveListener( OnContinue );
        }

        public void Show( string i_Text )
        {
            m_MessageText.text = i_Text;

            m_Overlay.SetActive( true );
            m_MessageBox.SetActive( true );
        }

        private void OnContinue()
        {
            Hide();

            RGVA.Sound.SoundManager.Instance.PlayButtonFx();
        }

        private void Hide()
        {
            m_Overlay.SetActive( false );
            m_MessageBox.SetActive( false );
        }

    
    }

}