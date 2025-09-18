using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using RGVA;
using TMPro;
using DG.Tweening;

namespace FingerprintIdentification
{ 
    public class TutorialManager : Singleton<TutorialManager>
    {
        [Header("Settings")]
        [SerializeField] private float FadeDuration = 0.5f;
        [SerializeField] private float ShowMesssageBoxDelay = 0.5f;

        public Toggle IsSkipTutorialNextTime;
        public CanvasGroup ScreenOverlay;

        public SoftMaskSlicerUiHandler[] SoftMaskSlicers;
        public GameObject[] StepMessageBoxes;
        public Button SkipButton;
        public Button ConfirmMatchButton;

        public GameObject[] FingerprintHighlights;
        
        private CanvasGroup cg;
        private int tutorialStep;

        public override void Start()
        {
            cg = GetComponent<CanvasGroup>();
            StartCoroutine( BeginTutorial() );
        }

        private void OnEnable()
        {
            SkipButton.onClick.AddListener( EndTutorial );
        }

        public override void OnDisable()
        {
            base.OnDisable();
            SkipButton.onClick.RemoveAllListeners();
        }

        IEnumerator BeginTutorial()
        {
            yield return SoftMaskSlicers[ tutorialStep ].FadeIn( FadeDuration ).WaitForCompletion();  // Open first hole
            
            // Show first message box after a brief delay
            yield return new WaitForSeconds( ShowMesssageBoxDelay );
            StepMessageBoxes[ tutorialStep ].SetActive( true );
        }

        public void Next()
        {
            StartCoroutine( NextCRTN() );
        }

        IEnumerator NextCRTN()
        {
            // Cover previous hole
            SoftMaskSlicers[ tutorialStep++ ].FadeOut( FadeDuration ); 

            if( tutorialStep == SoftMaskSlicers.Length )
            {
                EndTutorial();
                yield break;
            }

            // Open next hole
            yield return SoftMaskSlicers[ tutorialStep ].FadeIn( FadeDuration ).WaitForCompletion();
            
            // Show message box after a brief delay
            yield return new WaitForSeconds( ShowMesssageBoxDelay );
            StepMessageBoxes[ tutorialStep ].SetActive( true );

            // show highlights on the appropriate time
            print( tutorialStep );
            if( tutorialStep == 4 )
            {
                for (int i = 0; i < FingerprintHighlights.Length ; i++)
                {
                    FingerprintHighlights[ i ].SetActive( true );
                }
            }
        }

 

        private void EndTutorial()
        {
            Managers.Instance.GetLoadingManager().LoadScene(eSceneNames.AFISMain);

            //ScreenOverlay.gameObject.SetActive( true );
            //ConfirmMatchButton.interactable = true;
            //gameObject.SetActive( false );
        }
    }
}