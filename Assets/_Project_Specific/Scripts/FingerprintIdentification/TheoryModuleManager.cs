using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEngine.Events;
using RGVA;

namespace FingerprintIdentification
{ 
    public class TheoryModuleManager : Singleton<TheoryModuleManager>
    {
        //public delegate void SelectTheoryItemEvent( eTheoryItems i_Item );
        //public SelectTheoryItemEvent OnSelectTheoryItem;

        public TheoryUiHandler TheoryUiHandler;

        private eTheoryItems m_CurrentItemSelected;

        public override void Start()
        {
            base.Start();
            m_CurrentItemSelected = eTheoryItems.AFIS;
        }

        private void Update()
        {
            #if UNITY_EDITOR || UNITY_WEBGL
            if( Input.GetKeyDown( KeyCode.Backspace ) )
            {
                BackToMainMenu();
            }

            #elif UNITY_ANDROID
            //// if( Input.GetKeyDown( KeyCode.Escape ) )

            ////{
            ////    Managers.Instance.GetLoadingManager().LoadScene( eSceneNames.AFISMainMenu );
            ////}
            #endif
        }

        public void SetTheoryText( eTheoryItems i_Item )
        {
            m_CurrentItemSelected = i_Item;
            TheoryUiHandler.SetTheoryText( i_Item );
            TheoryUiHandler.HighligtItem( i_Item );
            // OnSelectTheoryItem?.Invoke( i_Item );
        }

        public bool IsCurrentlySelected( eTheoryItems i_Item )
        {
            return i_Item == m_CurrentItemSelected;
        }

        private void BackToMainMenu()
        {
            Managers.Instance.GetLoadingManager().LoadScene( eSceneNames.AFISMainMenu );
        }
    }
}