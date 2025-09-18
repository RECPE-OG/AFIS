using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Sirenix.OdinInspector;
using RGVA;
using RGVA.Sound;

namespace FingerprintIdentification
{ 
    public class TutorialUiHandler : MonoBehaviour
    {
        [SerializeField, ReadOnly] private TutorialFingerprintImageUiHandler m_TutorialFingerprintImageUiHandler;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_Prompt;
        [SerializeField, ReadOnly] private GameObject m_DescriptionHeader;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_DescriptionText;
        [SerializeField, ReadOnly] private GameObject m_HighlightInfoText;
        [SerializeField, ReadOnly] private Toggle m_ToggleForMobile;
        [SerializeField, ReadOnly] private GameObject m_KeyButtonImageForWeb;
        [SerializeField, ReadOnly] private GameObject m_BackInfoForWeb;
        [SerializeField, ReadOnly] private GameObject m_BackInfoForAndroid;
        [SerializeField, ReadOnly] private GameObject m_BackInfoForApple;
        [SerializeField, ReadOnly] private Button m_BackButtonForWeb;
        [SerializeField, ReadOnly] private Button m_BackButtonForAndroid;
        [SerializeField, ReadOnly] private Button m_BackButtonForApple;
        [SerializeField, ReadOnly] private Button m_StartExerciseButtonWeb;
        [SerializeField, ReadOnly] private Button m_StartExerciseButtonMobile;

        private string m_DefaultPromptText;
        private string m_ExercisePromptText;

        #if UNITY_EDITOR
        [Button]
        private void SetRef()
        {
            m_TutorialFingerprintImageUiHandler = transform.FindDeepChild<TutorialFingerprintImageUiHandler>("Tutorial Fingerprint", true);
            m_Prompt = transform.FindDeepChild<TextMeshProUGUI>("Prompt Text");
            m_DescriptionHeader = transform.FindDeepChild("HEADER-Description").gameObject;
            m_DescriptionText = transform.FindDeepChild<TextMeshProUGUI>("DescriptionText");
            m_HighlightInfoText = transform.FindDeepChild("HighightInfoText").gameObject;
            m_ToggleForMobile = transform.FindDeepChild<Toggle>("HighlightToggle");
            m_KeyButtonImageForWeb = transform.FindDeepChild("HKeyImage").gameObject;
            
            m_BackInfoForWeb = transform.FindDeepChild("Back (Web)").gameObject;
            m_BackInfoForAndroid = transform.FindDeepChild("Back (Android)").gameObject;
            m_BackInfoForApple = transform.FindDeepChild("Back (iOS)").gameObject;
            
            m_BackButtonForWeb = transform.FindDeepChild<Button>("BackButtonWeb");
            m_BackButtonForAndroid = transform.FindDeepChild<Button>("BackButtonAndroid");
            m_BackButtonForApple = transform.FindDeepChild<Button>("BackButton_iOS");

            m_StartExerciseButtonWeb = transform.FindDeepChild<Button>("StartExerciseButtonWeb");
            m_StartExerciseButtonMobile = transform.FindDeepChild<Button>("StartExerciseButtonMobile");
        }
        #endif

        private void Start()
        {
            TutorialModuleManager.Instance.TutorialUiHandler = this;
            m_HighlightInfoText.SetActive( false );

            #if UNITY_ANDROID || UNITY_IOS || UNITY_IPHONE
                m_ToggleForMobile.transform.parent.gameObject.SetActive( true );    
                m_StartExerciseButtonMobile.transform.parent.gameObject.SetActive( true );
                m_DefaultPromptText = m_Prompt.text = "Tap on a minutia to get more information about it.";
                m_ExercisePromptText = "Tap the name of the highlighted minutia in the fingerprint";
            #elif UNITY_WEBGL || UNITY_EDITOR
                m_KeyButtonImageForWeb.SetActive( true );    
                m_StartExerciseButtonWeb.transform.parent.gameObject.SetActive( true );
                m_DefaultPromptText = m_Prompt.text = "Hover on a minutia to get more information about it.";
                m_ExercisePromptText = "Click the name of the highlighted minutia in the fingerprint";
            #endif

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

            m_StartExerciseButtonWeb.onClick.AddListener( OnExcerciseButton );
            m_StartExerciseButtonMobile.onClick.AddListener( OnExcerciseButton );

            m_ToggleForMobile.onValueChanged.AddListener( OnToggleValueChanged );
        }

        private void OnDisable()
        {
            m_BackButtonForWeb.onClick.RemoveListener( OnClickExit );
            m_BackButtonForAndroid.onClick.RemoveListener( OnClickExit );
            m_BackButtonForApple.onClick.RemoveListener( OnClickExit );

            m_StartExerciseButtonWeb.onClick.RemoveListener( OnExcerciseButton );
            m_StartExerciseButtonMobile.onClick.RemoveListener( OnExcerciseButton );
        }

        private void OnClickExit()
        {
            Managers.Instance.GetLoadingManager().LoadScene( eSceneNames.AFISMainMenu );

            SoundManager.Instance.PlayButtonFx();
        }

        private void OnToggleValueChanged( bool i_IsOn )
        {
            m_TutorialFingerprintImageUiHandler.SetHighlightVisibility( i_IsOn );
        }

        private void OnExcerciseButton()
        {
            if( !TutorialModuleManager.Instance.IsExerciseMode )
                TutorialModuleManager.Instance.InitiateExerciseMode();
            else
                TutorialModuleManager.Instance.ExitExerciseMode();

            SoundManager.Instance.PlayButtonFx();
        }

        public void ToggleHighlightVisibilityOnFingerprintImage()
        {
            m_TutorialFingerprintImageUiHandler.ToggleHighlightVisibility();
        }

        public void ShowInfo( ePlotNames i_Minutia )
        {
            if( m_Prompt.gameObject.activeSelf )
            {
                m_Prompt.gameObject.SetActive( false );
                m_DescriptionHeader.SetActive( true );
                m_DescriptionText.gameObject.SetActive( true );
                m_HighlightInfoText.SetActive( true );
            }

            m_TutorialFingerprintImageUiHandler.HighlightMinutiae( i_Minutia );
            m_DescriptionText.text = TutorialConfig.Instance.GetMinutiaDescription( i_Minutia );

            #if UNITY_ANDROID || UNITY_IOS || UNITY_IPHONE
                m_ToggleForMobile.isOn = true;    
            #endif
        }

        public void HighlightMinutia( ePlotNames i_Minutia )
        {
            m_TutorialFingerprintImageUiHandler.HighlightMinutiae( i_Minutia );
        }

        public void SwitchToExercisePromptText()
        {
            m_DescriptionHeader.SetActive( false );
            m_DescriptionText.gameObject.SetActive( false );
            m_HighlightInfoText.SetActive( false );

            m_Prompt.gameObject.SetActive( true );
            m_Prompt.text = m_ExercisePromptText;
        }

        public void SwitchToDefaultPromptText()
        {
            m_Prompt.text = m_DefaultPromptText;
        }

        public void ResetExercisePromptText()
        {
            m_Prompt.text = m_ExercisePromptText;
        }

        public void DisplayMessageAndRevertToPrompt( string i_Message )
        {
            m_Prompt.text = i_Message;
            Invoke( nameof( ResetExercisePromptText ), 3f );
        }

    }
}