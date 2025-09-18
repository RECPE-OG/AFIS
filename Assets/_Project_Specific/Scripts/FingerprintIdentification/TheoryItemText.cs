using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using Sirenix.OdinInspector;
using RGVA.Sound;

namespace FingerprintIdentification
{
    public class TheoryItemText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Settings")]
        [SerializeField] private eTheoryItems m_TheoryItem;
        [SerializeField] private Color m_TextHighlightColor;
        [SerializeField] private Color m_TextSelectedColor;

        [Header("References")]
        [SerializeField, ReadOnly] private TextMeshProUGUI m_Text;

        private Color m_CurrentColor;

        public eTheoryItems TheoryItem => m_TheoryItem;

        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            m_Text = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void Start()
        {
            m_CurrentColor = m_Text.color;
            // TheoryModuleManager.Instance.OnSelectTheoryItem += UpdateTextFormatting;
            if( m_TheoryItem == eTheoryItems.AFIS )
                m_Text.fontWeight = FontWeight.Bold;
        }

        private void OnValidate()
        {
            m_Text.text = "o " + Regex.Replace( m_TheoryItem.ToString() , "(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", " $1");
        }
        #endif

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_Text.color = m_TextHighlightColor;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // m_Text.color = m_CurrentColor;

            m_Text.color = TheoryModuleManager.Instance.IsCurrentlySelected( m_TheoryItem ) ? m_TextSelectedColor : Color.white ;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            TheoryModuleManager.Instance.SetTheoryText( m_TheoryItem );

            SoundManager.Instance.PlayButtonFx();
        }

        //public void UpdateTextFormatting( eTheoryItems i_Item )
        //{
        //    if( m_TheoryItem == i_Item )
        //    {
        //        m_Text.fontWeight = FontWeight.Bold;
        //        m_Text.color = m_TextSelectedColor;
        //        m_CurrentColor = m_Text.color;
        //    }
        //    else
        //    {
        //        m_Text.fontWeight = FontWeight.Regular;
        //        m_Text.color = Color.white;
        //    }
        //}


        public void UpdateTextFormatting( bool i_IsHighlighted )
        {
            if( i_IsHighlighted )
            {
                m_Text.fontWeight = FontWeight.Bold;
                m_Text.color = m_TextSelectedColor;
                m_CurrentColor = m_Text.color;
            }
            else
            {
                m_Text.fontWeight = FontWeight.Regular;
                m_Text.color = Color.white;
            }
        }
    }
}