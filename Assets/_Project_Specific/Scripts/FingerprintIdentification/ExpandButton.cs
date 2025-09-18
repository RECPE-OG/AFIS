using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FingerprintIdentification
{ 
    public class ExpandButton : MonoBehaviour
    {
        public Button m_Button;
        public bool IsLatent;

        private bool IsExpanded;

        private void OnEnable()
        {
            m_Button.onClick.AddListener( OnClick );
        }

        private void OnDisable()
        {
            m_Button.onClick.RemoveAllListeners();
        }


        private void OnClick()
        {
            if( !IsExpanded )
            { 
                GameManager.Instance.ExpandWindow( IsLatent );
            }
            else
            {
                GameManager.Instance.RestoreDownWindow( IsLatent );
            }

            IsExpanded = !IsExpanded;

            RGVA.Sound.SoundManager.Instance.PlayButtonFx();
        }
    }
}