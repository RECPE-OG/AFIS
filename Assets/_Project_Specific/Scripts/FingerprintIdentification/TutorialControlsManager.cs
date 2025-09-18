using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RGVA;


namespace FingerprintIdentification
{ 
    public class TutorialControlsManager : Singleton<TutorialControlsManager>
    {

        private void Update()
        {
            if( Input.GetKeyDown( KeyCode.H ) && !TutorialModuleManager.Instance.IsExerciseMode )
            {
                TutorialModuleManager.Instance.TutorialUiHandler.ToggleHighlightVisibilityOnFingerprintImage();
            }
            #if UNITY_EDITOR || UNITY_WEBGL
            else if( Input.GetKeyDown( KeyCode.Backspace ) )
            {
                Managers.Instance.GetLoadingManager().LoadScene( eSceneNames.AFISMainMenu );
            }
            else if( Input.GetKeyDown( KeyCode.E ) )
            {
                if( !TutorialModuleManager.Instance.IsExerciseMode )
                    TutorialModuleManager.Instance.InitiateExerciseMode();
                else
                    TutorialModuleManager.Instance.ExitExerciseMode();
            }
            #elif UNITY_ANDROID || UNITY_IOS
            ////if( Input.GetKeyDown( KeyCode.Escape ) )
            ////{
            ////    // Managers.Instance.GetLoadingManager().LoadScene( eSceneNames.AFISMainMenu );
            ////}
            #endif
        }
    }}