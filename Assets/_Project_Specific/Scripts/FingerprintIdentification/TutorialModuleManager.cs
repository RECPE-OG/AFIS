using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using RGVA;


namespace FingerprintIdentification
{ 
    public class TutorialModuleManager : Singleton<TutorialModuleManager>
    {   
        public UnityEvent OnExerciseModeStart;
        public UnityEvent OnExerciseModeEnd;

        public TutorialUiHandler TutorialUiHandler;
        public PopUpMessageBox PopUpMessageBox;
        public bool IsExerciseMode = false;

        private List<ePlotNames> m_ExerciseItems;
        private int m_currentItem;

        public override void Start()
        {
            base.Start();
        }

        public void InitiateExerciseMode()
        {
            PopUpMessageBox.Show( "Exercise mode started." );

            IsExerciseMode = true;
            m_currentItem = 0;
            GenerateExerciseItems();
            TutorialUiHandler.HighlightMinutia( m_ExerciseItems[ m_currentItem ] );
            TutorialUiHandler.SwitchToExercisePromptText();

            OnExerciseModeStart?.Invoke();
        }

        public void ExitExerciseMode()
        {
            PopUpMessageBox.Show( "Exercise mode ended" );
            ExitExerciseModeFunction();
        }

        private void GenerateExerciseItems()
        {
            List<int> l_indices = new List<int>();

            int l_itemCount = System.Enum.GetValues( typeof( ePlotNames ) ).Length;
            
            int l_randomIndex;
            for (int i = 0; i < l_itemCount - 1; i++)
            {
                do
                {
                    l_randomIndex = Random.Range( 0, l_itemCount );
                } while ( l_indices.FindAll( item => item == l_randomIndex ).Count > 0 || l_randomIndex == (int) ePlotNames.None );
                l_indices.Add( l_randomIndex );
            }

            m_ExerciseItems = new List<ePlotNames>();
            for (int i = 0; i < l_indices.Count; i++)
            {
                m_ExerciseItems.Add( (ePlotNames) l_indices[ i ] );
            }
        }

        public bool CheckAnswer( ePlotNames i_Answer )
        {
            if( i_Answer == m_ExerciseItems[ m_currentItem ] )
            {
                if( ++m_currentItem < m_ExerciseItems.Count )
                { 
                    TutorialUiHandler.DisplayMessageAndRevertToPrompt( "Correct answer!" );
                    TutorialUiHandler.HighlightMinutia( m_ExerciseItems[ m_currentItem ] );
                }
                else
                {
                    PopUpMessageBox.Show( "Exercise complete" );
                    ExitExerciseModeFunction();
                }
                return true;
            }
            else
            {
                TutorialUiHandler.DisplayMessageAndRevertToPrompt( "Incorrect answer. Try again." );
                return false;
            }
        }

        private void ExitExerciseModeFunction()
        {
            TutorialUiHandler.SwitchToDefaultPromptText();
            TutorialUiHandler.HighlightMinutia( ePlotNames.None );
            IsExerciseMode = false;
        }
    }

}