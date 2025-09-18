using UnityEngine;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine.EventSystems;
using RGVA;

namespace FingerprintIdentification
{ 
    public class ContinueButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
    
        [Header("References")] 
        [SerializeField, ReadOnly] protected TextMeshProUGUI m_Text;

        [Button]
        protected virtual void SetRef()
        {
            m_Text = transform.FindDeepChild<TextMeshProUGUI>("Confirm Button Text");
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_Text.fontStyle = FontStyles.Bold;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_Text.fontStyle = FontStyles.Normal;
        }
    }
}