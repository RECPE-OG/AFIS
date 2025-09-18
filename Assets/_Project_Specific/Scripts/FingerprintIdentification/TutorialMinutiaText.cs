using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Sirenix.OdinInspector;
using RGVA.Sound;

namespace FingerprintIdentification
{
    public class TutorialMinutiaText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Settings")]
        [SerializeField] private ePlotNames m_Minutia;
        [SerializeField] private Color m_TextHighlightColor;

        [Header("References")]
        [SerializeField, ReadOnly] private TextMeshProUGUI m_Text;
        [SerializeField, ReadOnly] private Button m_Button;

        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            m_Text = GetComponentInChildren<TextMeshProUGUI>();
            m_Button = GetComponent<Button>();
        }
        #endif

        private void Start()
        {
            TutorialModuleManager.Instance.OnExerciseModeStart.AddListener( ResetTextColor );
        }

        private void ResetTextColor()
        {
            m_Text.color = Color.white;
        }


#if UNITY_ANDROID || UNITY_IOS || UNITY_IPHONE
        private void OnEnable()
        {
            m_Button.onClick.AddListener( OnButtonClick );   
        }

        private void OnDisable()
        {
            m_Button.onClick.RemoveListener( OnButtonClick );   
        }

        private void OnButtonClick()
        {
            if( !TutorialModuleManager.Instance.IsExerciseMode )
            { 
                TutorialModuleManager.Instance.TutorialUiHandler.ShowInfo( m_Minutia );
            }
        }
#endif

        public void OnPointerEnter(PointerEventData eventData)
        {
            if( !TutorialModuleManager.Instance.IsExerciseMode )
            { 
                TutorialModuleManager.Instance.TutorialUiHandler.ShowInfo( m_Minutia );
            }
            m_Text.color = m_TextHighlightColor;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            
            m_Text.color = Color.white;

        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if( TutorialModuleManager.Instance.IsExerciseMode )
            {
                ColorResponseToAnswer( TutorialModuleManager.Instance.CheckAnswer( m_Minutia ) );
            }

            SoundManager.Instance.PlayButtonFx();
        }

        public void ColorResponseToAnswer( bool i_IsCorrect )
        {
            if( i_IsCorrect )
                m_Text.color = Color.green;
            else
                m_Text.color = Color.red;

            Invoke( nameof( ResetTextColor ), 2.5f );
        }


    }
}