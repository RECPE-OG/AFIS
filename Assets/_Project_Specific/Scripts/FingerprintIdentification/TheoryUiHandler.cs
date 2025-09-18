using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Sirenix.OdinInspector;
using RGVA;
using RGVA.Sound;

namespace FingerprintIdentification
{ 
    public class TheoryUiHandler : MonoBehaviour
    {
        [SerializeField, ReadOnly] private TextMeshProUGUI m_TheoryText;
        [SerializeField, ReadOnly] private List<TheoryItemText> m_TheoryItemTexts;

        [SerializeField, ReadOnly] private GameObject m_BackInfoForWeb;
        [SerializeField, ReadOnly] private GameObject m_BackInfoForAndroid;
        [SerializeField, ReadOnly] private GameObject m_BackInfoForApple;
        [SerializeField, ReadOnly] private Button m_BackButtonForWeb;
        [SerializeField, ReadOnly] private Button m_BackButtonForAndroid;
        [SerializeField, ReadOnly] private Button m_BackButtonForApple;

        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            m_TheoryText = transform.FindDeepChild<TextMeshProUGUI>("TheoryContent");
            m_TheoryItemTexts =  transform.FindDeepChild("TheoryItemsContainer").GetComponentsInChildren<TheoryItemText>().ToList<TheoryItemText>();

            m_BackInfoForWeb = transform.FindDeepChild("Back (Web)").gameObject;
            m_BackInfoForAndroid = transform.FindDeepChild("Back (Android)").gameObject;
            m_BackInfoForApple = transform.FindDeepChild("Back (iOS)").gameObject;
            m_BackButtonForWeb = transform.FindDeepChild<Button>("BackButtonWeb");
            m_BackButtonForAndroid = transform.FindDeepChild<Button>("BackButtonAndroid");
            m_BackButtonForApple = transform.FindDeepChild<Button>("BackButton_iOS");
        }

        #endif

        // Start is called before the first frame update
        void Start()
        {
            TheoryModuleManager.Instance.TheoryUiHandler = this;

            #if UNITY_ANDROID
                m_BackInfoForAndroid.SetActive( true );    
            #elif UNITY_IOS || UNITY_IPHONE
                m_BackInfoForApple.SetActive( true );    
            #elif UNITY_WEBGL || UNITY_EDITOR
                m_BackInfoForWeb.SetActive( true );    
            #endif
        }

        private void OnEnable()
        {
            m_BackButtonForWeb.onClick.AddListener( OnClickExit );
            m_BackButtonForAndroid.onClick.AddListener( OnClickExit );
            m_BackButtonForApple.onClick.AddListener( OnClickExit );
        }

        private void OnDisable()
        {
            m_BackButtonForWeb.onClick.RemoveListener( OnClickExit );
            m_BackButtonForAndroid.onClick.RemoveListener( OnClickExit );
            m_BackButtonForApple.onClick.RemoveListener( OnClickExit );
        }

        private void OnClickExit()
        {
            Managers.Instance.GetLoadingManager().LoadScene( eSceneNames.AFISMainMenu );

            SoundManager.Instance.PlayButtonFx();
        }

        public void SetTheoryText( eTheoryItems i_Item )
        {
            m_TheoryText.text = TheoryConfig.Instance.GetTheoryText( i_Item );
        }

        public void HighligtItem( eTheoryItems i_Item )
        {
            for (int i = 0; i < m_TheoryItemTexts.Count; i++)
            {
                 m_TheoryItemTexts[ i ].UpdateTextFormatting( m_TheoryItemTexts[ i ].TheoryItem == i_Item );
            }
        }

    }
}