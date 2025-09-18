using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using RGVA;

namespace FingerprintIdentification
{ 
    public class TutorialFingerprintImageUiHandler : MonoBehaviour
    {
        [SerializeField, ReadOnly] private Image[] SpecificMinutiae;

        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            SpecificMinutiae = transform.FindDeepChild("Minutiae Container").GetComponentsInChildren<Image>();
        }
        #endif

        public void HighlightMinutiae( ePlotNames i_Minutia )
        {
            for (int i = 0; i < SpecificMinutiae.Length; i++)
            {
                SpecificMinutiae[ i ].gameObject.SetActive( i == (int)i_Minutia );
            }            
            SpecificMinutiae[ 0 ].transform.parent.gameObject.SetActive( true );
        }

        public void ToggleHighlightVisibility()
        {
            SpecificMinutiae[ 0 ].transform.parent.gameObject.SetActive( !SpecificMinutiae[ 0 ].transform.parent.gameObject.activeSelf );
        }

        public void SetHighlightVisibility( bool i_IsVisible )
        {
            SpecificMinutiae[ 0 ].transform.parent.gameObject.SetActive( i_IsVisible );
        }
    }
}