using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Sirenix.OdinInspector;
using RGVA;

namespace FingerprintIdentification
{ 
    public class SimpleNoticeUiHandler : Singleton<SimpleNoticeUiHandler>
    {
        [SerializeField, ReadOnly] private GameObject m_UiContainer;
        [SerializeField, ReadOnly] private Button m_OkButton;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_MessageText;


        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            m_UiContainer = transform.FindDeepChild("UiContainer").gameObject;
            m_OkButton = transform.FindDeepChild<Button>("OkButton");
            m_MessageText = transform.FindDeepChild<TextMeshProUGUI>("MessageText");
        }
        #endif

        private void OnEnable()
        {
            m_OkButton.onClick.AddListener( HideNotice );
        }


        public override void OnDisable()
        {
            base.OnDisable();
            m_OkButton.onClick.RemoveListener( HideNotice );
        }


        public void ShowNotice()
        {
            m_UiContainer.SetActive(true);
        }


        private void HideNotice()
        {
            m_UiContainer.SetActive(false);
        }

    }

}