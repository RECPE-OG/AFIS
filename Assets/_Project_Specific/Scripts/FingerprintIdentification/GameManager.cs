using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using TMPro;
using RGVA;

namespace FingerprintIdentification
{
    public delegate void LabelSelectedEvent( string i_LabelName );
    

    public class GameManager : Singleton<GameManager>
    {
        public LabelSelectedEvent OnLabelSelected;

        [Header("Public Properties")]
        public Transform MainCanvas;
        public int NumberOfCandidates = 3;
        public GameObject LatentFingerprintFrameOnScene;
        public GameObject CandidateFingerprintsFrameOnScene;

        [Header("Settings")]
        [SerializeField] private int m_Attempts = 3;
        [SerializeField] private bool m_IsCorrectStandardPrintSelected;
        [SerializeField] private int m_NumberOfRounds = 3;
        [SerializeField] private int m_RequiredPlots = 3;
        [SerializeField] private bool b_IsEnabledHighlightCorrectPlots = false;


        [Header("References")]
        [SerializeField, ReadOnly] private Transform m_FingerprintFramesContainer;
        [SerializeField, ReadOnly] private Transform m_CandidatesContainer;
        [SerializeField, ReadOnly] private Transform m_CandidatesSubContainer;
        [SerializeField, ReadOnly] private Transform m_CandidateList;
        [SerializeField, ReadOnly] private MessageBoxLabelChoices m_LabelChoicesMsgBox;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_LabelCounterTextOnQuestioned;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_LabelCounterTextOnStandard;
        [SerializeField, ReadOnly] private Button m_ConfirmButton;
        [SerializeField, ReadOnly] private TextMeshProUGUI m_ConfirmButtonText;
        [SerializeField, ReadOnly] private GameObject m_CandidateListInputBlocker; // to be used for interactive tutorial. also needed: blocker for fp frames, control buttons etc.
        [SerializeField, ReadOnly] private TextMeshProUGUI m_RoundText;
        [SerializeField, ReadOnly] private Toggle m_HighlightToggle;
        [SerializeField, ReadOnly] private Image m_HighlightToggleDisabledOverlay; // 
        // [SerializeField, ReadOnly] private Transform m_ButtonsContainer;

        [Header("Prefabs")]
        [SerializeField] private GameObject LatentFingerprintFrame;
        [SerializeField] private GameObject CandidateFingerprintsFrame;
        [SerializeField] private GameObject CandidateButtonPrefab;

        private FingerprintScript m_LatentFingerprint;
        private ScrollRect m_ScrollRectLatent;
        private ScrollRect m_ScrollRectKnown;
        private TextMeshProUGUI m_FooterText;

        private FingerprintScript[] m_CandidateFingerprints;
        private FingerprintScript m_SelectedCandidateFingerprint;
        private Plot[] m_PlotsOnLatent;
        private Plot[] m_PlotsOnCandidate;

        private ePlotNames[] m_AnswerKeyForQuestioned;
        public  ePlotNames[][] m_AnswerKeysForStandardPrints;

        private ePlotNames[] m_PlayerAnswersForQuestioned;
        private ePlotNames[][] m_PlayerAnswersForStandardPrints;

        private float[] m_StandardPercents;

        private int m_IdOfClickedRegion;
        private int m_IndexOfSelectedStandardPrint;
        private eFingerprintTypes m_TypeOfPrintOfTheClickedRegion;
        private int m_TotalNumOfPlots = 12;

        private List<CandidateListOption> m_CandidateListOptions = new List<CandidateListOption>();

        

        #region Resize Frame
        private Vector2 m_DefaultAnchoredPosition_Latent;
        private Vector2 m_DefaultAnchoredPosition_Known;

        private Vector2 m_DefaultSize_Latent;
        private Vector2 m_DefaultSize_Known;

        private Vector2 m_DefaultAnchoredMin_Latent;
        private Vector2 m_DefaultAnchoredMax_Latent;
        private Vector2 m_DefaultAnchoredMin_Known;
        private Vector2 m_DefaultAnchoredMax_Known;
        
        private RectTransform m_FramesContainerRT;
        private RectTransform m_LatentRT;
        private RectTransform m_KnownRT;

        private int m_CurrentRound = 1;
        #endregion

        private string m_OriginalText;
        private string m_Phase2Text = "Confirm Labels";
        private List<string> m_PreviousLoadedFingerprints = new List<string>();
        private List<int> m_Scores = new List<int>();

        private class AnswerStruct
        {
            public ePlotNames[] Answers;
        }

        [Button]
        public void SetRef()
        {
            MainCanvas = transform; // GameObject.Find("UI Canvas and Game Manager").transform;
            m_CandidateList = transform.FindDeepChild("Candidate List");
            m_CandidatesSubContainer = transform.FindDeepChild( "Candidate List-SubContainer" );
            m_FingerprintFramesContainer = transform.FindDeepChild("Fingerprint Frames").transform;
            m_CandidatesContainer = transform.FindDeepChild("Candidate Layout Group").transform;
            m_LabelChoicesMsgBox = transform.FindDeepChild<MessageBoxLabelChoices>( "MessageBox - Label Choices" );
            m_LabelCounterTextOnQuestioned = transform.FindDeepChild<TextMeshProUGUI>("CounterText - Questioned");
            m_LabelCounterTextOnStandard = transform.FindDeepChild<TextMeshProUGUI>("CounterText - Standard");
            m_ConfirmButton = transform.FindDeepChild<Button>("Confirm Button");
            m_ConfirmButtonText = transform.FindDeepChild<TextMeshProUGUI>("ConfirmButtonText");
            m_CandidateListInputBlocker = transform.FindDeepChild<Image>("InputBlocker - CandidateList").gameObject;
            m_RoundText = transform.FindDeepChild<TextMeshProUGUI>("RoundText");
            m_HighlightToggle = transform.FindDeepChild<Toggle>("HightlightToggle");
            m_HighlightToggleDisabledOverlay = transform.FindDeepChild<Image>("HighlightToggleDisabledOverlay");
        }        

        public override void Start()
        {
            m_OriginalText = m_ConfirmButtonText.text;

            m_ConfirmButton.onClick.AddListener( CheckAnswers );

            m_KnownRT = CandidateFingerprintsFrameOnScene.transform as RectTransform;
            m_LatentRT = LatentFingerprintFrameOnScene.transform as RectTransform;

            m_DefaultAnchoredPosition_Known = m_KnownRT.anchoredPosition;
            m_DefaultAnchoredPosition_Latent = m_LatentRT.anchoredPosition;

            m_DefaultSize_Known = m_KnownRT.sizeDelta;
            m_DefaultSize_Latent = m_LatentRT.sizeDelta;

            m_DefaultAnchoredMax_Known = m_KnownRT.anchorMax;
            m_DefaultAnchoredMin_Known = m_KnownRT.anchorMin;

            m_DefaultAnchoredMax_Latent = m_KnownRT.anchorMax;
            m_DefaultAnchoredMin_Latent = m_KnownRT.anchorMin;

            m_FramesContainerRT = m_FingerprintFramesContainer as RectTransform;

            // TODO optimize? is using a list better?
            m_AnswerKeysForStandardPrints = new ePlotNames[ NumberOfCandidates ][];
            m_StandardPercents = new float[ NumberOfCandidates ];

            m_PlayerAnswersForQuestioned = new ePlotNames[ m_TotalNumOfPlots ];
            for (int i = 0; i < m_PlayerAnswersForQuestioned.Length; i++)
            {
                m_PlayerAnswersForQuestioned[ i ] = ePlotNames.None;
            }

            m_PlayerAnswersForStandardPrints = new ePlotNames[ NumberOfCandidates ][];
            for (int i = 0; i < m_PlayerAnswersForStandardPrints.Length; i++)
            {
                m_PlayerAnswersForStandardPrints[ i ] = new ePlotNames[ m_TotalNumOfPlots ];
                for( int j = 0; j < m_PlayerAnswersForStandardPrints[ i ].Length; j++ )
                {
                    m_PlayerAnswersForStandardPrints[ i ][ j ] = ePlotNames.None;
                }
            }

            // load fingerprints from resources
            GameObject[] loadedCandidates = new GameObject[NumberOfCandidates];
            GameObject loadedLatent = FingerprintsLoader.GetLatentFingerprint(out loadedCandidates, NumberOfCandidates);

            m_HighlightToggle.onValueChanged.AddListener( OnHighlightToggled );

            #region Initialize scene game objects

            // Create frames
            GameObject instanceOfLatentFingerprintFrame = LatentFingerprintFrameOnScene;
            GameObject instanceOfCandidateFingerprintsFrame = CandidateFingerprintsFrameOnScene;

            // Assign objects to variables
            m_ScrollRectLatent = instanceOfLatentFingerprintFrame.transform.FindDeepChild<ScrollRect>("Scroll View - Latent"); 
            m_ScrollRectKnown = instanceOfCandidateFingerprintsFrame.transform.FindDeepChild<ScrollRect>("Scroll View - Candidate");
            m_FooterText = instanceOfCandidateFingerprintsFrame.transform.FindDeepChild<TextMeshProUGUI>("Footer - Selected Candidate");

            // Add loaded latent to latent frame
            Transform scrollView_viewPort_latent = instanceOfLatentFingerprintFrame.transform.FindDeepChild<Transform>("Viewport");
            GameObject instanceOfLoadedLatent = Instantiate(loadedLatent, scrollView_viewPort_latent);

            // Store latent in a variable
            m_LatentFingerprint = instanceOfLoadedLatent.GetComponent<FingerprintScript>();
            m_ScrollRectLatent.content = (RectTransform)m_LatentFingerprint.transform;
            // TODO optimize
            m_AnswerKeyForQuestioned = m_LatentFingerprint.AnswerKey; // get answer key

            // Store ID of loaded fingerprint
            m_PreviousLoadedFingerprints.Add( m_LatentFingerprint.ID.Replace( "FP", "" ) );

            // Set container frame for latent
            m_LatentFingerprint.FrameContainer = instanceOfLatentFingerprintFrame.GetComponent<FingerprintFrame>();

            // Add candidates to the candidate frame
            Transform scrollView_viewPort_candidate = instanceOfCandidateFingerprintsFrame.transform.FindDeepChild<Transform>("Viewport");
            m_CandidateFingerprints = new FingerprintScript[loadedCandidates.Length];
            for (int i = 0; i < loadedCandidates.Length; i++)
            {
                GameObject candidateObject = Instantiate(loadedCandidates[i], scrollView_viewPort_candidate);
                m_CandidateFingerprints[i] = candidateObject.GetComponent<FingerprintScript>();
                // TODO optimize
                m_AnswerKeysForStandardPrints[ i ] = m_CandidateFingerprints[i].AnswerKey; // get answer key

                // set container frame
                m_CandidateFingerprints[i].FrameContainer = instanceOfCandidateFingerprintsFrame.GetComponent<FingerprintFrame>();

                if (i == 0)
                {
                    m_SelectedCandidateFingerprint = m_CandidateFingerprints[i]; // Set first candidate as selected candidate by default
                    m_ScrollRectKnown.content = (RectTransform)m_CandidateFingerprints[i].transform;
                }
                else
                    candidateObject.SetActive(false); // deactivate other candidates


            }

            // Populate candidate list
            FingerprintScript fs;
            CandidateListOption clo;
            for (int i = 0; i < loadedCandidates.Length; i++)
            {
                fs = loadedCandidates[i].GetComponent<FingerprintScript>();
                clo = Instantiate(CandidateButtonPrefab, m_CandidatesContainer).GetComponent<CandidateListOption>();
                clo.Initialize(fs.Sprite, fs.ID, i + 1);
                m_CandidateListOptions.Add( clo );
            }
            #endregion
        }

        private void OnHighlightToggled( bool i_IsOn )
        {
            if( m_IsCorrectStandardPrintSelected  )
            { 
                m_LatentFingerprint.SetHighlightOfRegions( i_IsOn );
                m_SelectedCandidateFingerprint.SetHighlightOfRegions( i_IsOn );
            }
        }

        private void Reset()
        {
            m_IsCorrectStandardPrintSelected = false;
            m_Attempts = 3;

            m_ConfirmButtonText.text = m_OriginalText;

            m_HighlightToggle.isOn = false;
            m_HighlightToggle.interactable = false;
            m_HighlightToggleDisabledOverlay.gameObject.SetActive( true );
            
            SetLabelCounterTextForQuestioned( 0 );
            SetLabelCounterTextForStandard( 0 );


            // TODO optimize? is using a list better?
            //m_AnswerKeysForStandardPrints = new ePlotNames[ NumberOfCandidates ][];
            //m_StandardPercents = new float[ NumberOfCandidates ];

            // m_PlayerAnswersForQuestioned = new ePlotNames[ 12 ];
            for (int i = 0; i < m_PlayerAnswersForQuestioned.Length; i++)
            {
                m_PlayerAnswersForQuestioned[ i ] = ePlotNames.None;
            }

            // m_PlayerAnswersForStandardPrints = new ePlotNames[ NumberOfCandidates ][];
            for (int i = 0; i < m_PlayerAnswersForStandardPrints.Length; i++)
            {
                //m_PlayerAnswersForStandardPrints[ i ] = new ePlotNames[ 12 ];
                for( int j = 0; j < m_PlayerAnswersForStandardPrints[ i ].Length; j++ )
                {
                    m_PlayerAnswersForStandardPrints[ i ][ j ] = ePlotNames.None;
                }
            }

            // load fingerprints from resources
            GameObject[] loadedCandidates = new GameObject[NumberOfCandidates];
            GameObject loadedLatent = FingerprintsLoader.GetLatentFingerprint(out loadedCandidates, NumberOfCandidates, m_PreviousLoadedFingerprints );

            #region Initialize scene game objects

            // Create frames
            GameObject instanceOfLatentFingerprintFrame = LatentFingerprintFrameOnScene;
            GameObject instanceOfCandidateFingerprintsFrame = CandidateFingerprintsFrameOnScene;

            // Clear previous latent
            Destroy( m_LatentFingerprint.gameObject );

            // Add loaded latent to latent frame
            Transform scrollView_viewPort_latent = instanceOfLatentFingerprintFrame.transform.FindDeepChild<Transform>("Viewport");
            GameObject instanceOfLoadedLatent = Instantiate(loadedLatent, scrollView_viewPort_latent);

            // Store latent in a variable
            m_LatentFingerprint = instanceOfLoadedLatent.GetComponent<FingerprintScript>();
            m_ScrollRectLatent.content = (RectTransform)m_LatentFingerprint.transform;
            // TODO optimize
            m_AnswerKeyForQuestioned = m_LatentFingerprint.AnswerKey; // get answer key
            // Store ID of loaded fingerprint
            m_PreviousLoadedFingerprints.Add( m_LatentFingerprint.ID.Replace( "FP", "" ) );

            // Set container frame for latent
            m_LatentFingerprint.FrameContainer = instanceOfLatentFingerprintFrame.GetComponent<FingerprintFrame>();

            

            // Clear previous candidates
            Transform scrollView_viewPort_candidate = instanceOfCandidateFingerprintsFrame.transform.FindDeepChild<Transform>("Viewport");
            FingerprintScript[] previousCandidates = scrollView_viewPort_candidate.GetComponentsInChildren<FingerprintScript>();
            for (int i = 0; i < previousCandidates.Length; i++)
            {
                Destroy( previousCandidates[ i ].gameObject );
            }

            // Add candidates to the candidate frame
            m_CandidateFingerprints = new FingerprintScript[loadedCandidates.Length];
            for (int i = 0; i < loadedCandidates.Length; i++)
            {
                GameObject candidateObject = Instantiate(loadedCandidates[i], scrollView_viewPort_candidate);
                m_CandidateFingerprints[i] = candidateObject.GetComponent<FingerprintScript>();
                // TODO optimize
                m_AnswerKeysForStandardPrints[ i ] = m_CandidateFingerprints[i].AnswerKey; // get answer key

                // set container frame
                m_CandidateFingerprints[i].FrameContainer = instanceOfCandidateFingerprintsFrame.GetComponent<FingerprintFrame>();

                if (i == 0)
                {
                    m_SelectedCandidateFingerprint = m_CandidateFingerprints[i]; // Set first candidate as selected candidate by default
                    m_FooterText.text = "Fingerprint 1";
                    m_ScrollRectKnown.content = (RectTransform)m_CandidateFingerprints[i].transform;
                }
                else
                    candidateObject.SetActive(false); // deactivate other candidates


            }

            // Activate list of candidate standard fingerprints
            m_CandidatesSubContainer.gameObject.SetActive( true );

            // Clear previous options
            GameObject gObjToDestory = null;
            for (int i = m_CandidateListOptions.Count - 1; i >= 0; i--)
            {
                gObjToDestory = m_CandidateListOptions[ i ].gameObject;
                m_CandidateListOptions.RemoveAt( i );
                Destroy( gObjToDestory );
            }

            // Populate candidate list
            FingerprintScript fs;
            CandidateListOption clo;
            for (int i = 0; i < loadedCandidates.Length; i++)
            {
                fs = loadedCandidates[i].GetComponent<FingerprintScript>();
                clo = Instantiate(CandidateButtonPrefab, m_CandidatesContainer).GetComponent<CandidateListOption>();
                clo.Initialize(fs.Sprite, fs.ID, i + 1);
                m_CandidateListOptions.Add( clo );
            }
            #endregion
        }

        public void SetPanning(bool i_isEnabled)
        {
            m_ScrollRectLatent.horizontal = i_isEnabled;
            m_ScrollRectLatent.vertical = i_isEnabled;

            m_ScrollRectKnown.horizontal = i_isEnabled;
            m_ScrollRectKnown.vertical = i_isEnabled;
        }

        public void CheckAnswers()
        {
            if( !m_IsCorrectStandardPrintSelected )
            { 
                if( m_LatentFingerprint.ID != m_SelectedCandidateFingerprint.ID )
                {
                    m_Attempts--;
                    if( m_Attempts > 0 )
                    { 
                        UIMessagesHandler.Instance.DisplayMessage( "Incorrect standard fingerprint selected. Please choose another one. (Attempts remaining: " + m_Attempts.ToString() + ")", false );
                    }
                    else
                    {
                        m_CurrentRound++;
                        m_Scores.Add( 0 );

                        if( m_CurrentRound <= m_NumberOfRounds )
                        { 
                            m_RoundText.text = "ROUND " + m_CurrentRound;
                            UIMessagesHandler.Instance.DisplayMessage( "Incorrect standard fingerprint selected. All attempts used. Click continue to proceed to round " + m_CurrentRound + ".", false );
                            Reset();
                        }
                        else
                        {
                            UIMessagesHandler.Instance.DisplayMessage( "Incorrect standard fingerprint selected. All attempts used. Click continue to proceed to results.", false, ShowResults);
                        }
                    }
                    return;
                }
                else
                {
                    // toggle flag
                    m_IsCorrectStandardPrintSelected = true;
                    
                    // display message
                    UIMessagesHandler.Instance.DisplayMessage( "Correct standard fingerprint selected. Click continue to start labelling highlighted minutiae.", false );

                    // enable labelling
                    m_LatentFingerprint.SetActiveOfRegions( true );
                    m_SelectedCandidateFingerprint.SetActiveOfRegions( true );

                    // Toggle highlight toggle
                    m_HighlightToggle.isOn = true;
                    m_HighlightToggle.interactable = true;
                    m_HighlightToggleDisabledOverlay.gameObject.SetActive( false );

                    // disable changing of selected standard fingerprint
                    m_CandidatesSubContainer.gameObject.SetActive( false );

                    // update button text
                    m_ConfirmButtonText.text = m_Phase2Text;

                    return;                    
                }
            }

            
            for (int i = 0; i < m_PlayerAnswersForQuestioned.Length; i++)
            {
                if (m_PlayerAnswersForQuestioned[i] == ePlotNames.None)
                {
                    UIMessagesHandler.Instance.DisplayMessage("Please label all highlighted characteristics in the questioned fingerprint.", false);
                    return;
                }
            }

            for (int i = 0; i < m_PlayerAnswersForStandardPrints[m_IndexOfSelectedStandardPrint].Length; i++)
            {
                if (m_PlayerAnswersForStandardPrints[m_IndexOfSelectedStandardPrint][i] == ePlotNames.None)
                {
                    UIMessagesHandler.Instance.DisplayMessage("Please label all highlighted characteristics in the standard fingerprint.", false);
                    return;
                }
            }

            StartCoroutine(CheckAnswersCRTN());
        }

        IEnumerator CheckAnswersCRTN()
        {          

            bool[] CorrectAnswersLatent = new bool[m_TotalNumOfPlots];
            bool[] CorrectAnswersKnown = new bool[m_TotalNumOfPlots];
            int CountOfCorrectAnswers = 0;

            for (int i = 0; i < m_PlayerAnswersForQuestioned.Length; i++)
            {
                CorrectAnswersLatent[ i ] =  m_PlayerAnswersForQuestioned[ i ] == m_AnswerKeyForQuestioned[ i ];
            }

            for (int i = 0; i < m_PlayerAnswersForStandardPrints[ m_IndexOfSelectedStandardPrint ].Length; i++)
            {
                CorrectAnswersKnown[ i ] = m_PlayerAnswersForStandardPrints[ m_IndexOfSelectedStandardPrint ][ i ] == m_AnswerKeysForStandardPrints[ m_IndexOfSelectedStandardPrint ][ i ];
            }

            for (int i = 0; i < CorrectAnswersLatent.Length; i++)
            {
                if( CorrectAnswersLatent[ i ] && CorrectAnswersKnown[ i ] )
                    CountOfCorrectAnswers++;
            }
    
            m_Scores.Add( CountOfCorrectAnswers );

            if( m_CurrentRound < m_NumberOfRounds )
            {
                m_CurrentRound++;
                m_RoundText.text = "ROUND " + m_CurrentRound;                

                UIMessagesHandler.Instance.DisplayMessage( "Answers saved. Click continue to proceed to round " + m_CurrentRound + "." );

                Reset();

                yield break;
            }
            else
            {
                ShowResults();
            }

            yield break;
        }

        public void ShowResults()
        {
            // Calcucate scores and then display in a message box
            float total = 0f;
            List<string> gradesText = new List<string>();
            float grade;
            for (int i = 0; i < m_Scores.Count; i++)
            {
                total += m_Scores[ i ];
                grade = (float)m_Scores[ i ] / (int) m_TotalNumOfPlots * 100f;
                gradesText.Add( string.Format("{0:F2}%", grade) );
            }

            total = ( total / ( m_TotalNumOfPlots * m_NumberOfRounds ) ) * 100f;
            gradesText.Add( string.Format("{0:F2}%", total) );

            UIMessagesHandler.Instance.DisplayMessage( "Grades\n" +
                                                        "Round 1: " + gradesText[ 0 ] + "\n" +
                                                        "Round 2: " + gradesText[ 1 ] + "\n" + 
                                                        "Round 3: " + gradesText[ 2 ] + "\n" +
                                                        "Final grade: " + gradesText[ 3 ], true );
        }

        public void SetSelectedCandidate(string i_ID)
        {
            for (int i = 0; i < m_CandidateFingerprints.Length; i++)
            {
                if (m_CandidateFingerprints[i].ID == i_ID)
                {
                    m_IndexOfSelectedStandardPrint = i;
                    m_CandidateFingerprints[i].transform.gameObject.SetActive(true);
                    m_ScrollRectKnown.content = (RectTransform)m_CandidateFingerprints[i].transform;
                    m_SelectedCandidateFingerprint = m_CandidateFingerprints[i];
                    m_FooterText.text = "Fingerprint " + (i + 1);
                }
                else
                {
                    m_CandidateFingerprints[i].transform.gameObject.SetActive(false);
                }
            }

            SetInteractabilityOfPlots(PlayerInputManager.Instance.InputMode == eInputModes.RemovePlot);
            UpdateLabelCounters();
            // UpdateCandidatePercents();
        }

        private void UpdateCandidatePercents()
        {
            for (int i = 0; i < m_CandidateListOptions.Count; i++)
            {
                m_CandidateListOptions[ i ].SetPercent( string.Format("{0:F0}", m_StandardPercents[ i ] ) );
            }
        }

        public void SetInteractabilityOfPlots(bool i_isClickable)
        {
            Plot[] latentPrintPlots = m_LatentFingerprint.transform.GetComponentsInChildren<Plot>();
            if (latentPrintPlots.Length > 0) for (int i = 0; i < latentPrintPlots.Length; i++) latentPrintPlots[i].SetInteractability(i_isClickable);

            Plot[] candidatePrintPlots = m_SelectedCandidateFingerprint.transform.GetComponentsInChildren<Plot>();
            if (candidatePrintPlots.Length > 0) for (int i = 0; i < candidatePrintPlots.Length; i++) candidatePrintPlots[i].SetInteractability(i_isClickable);
        }

        public void PromptForLabelInput( int i_RegionId, eFingerprintTypes i_TypeOfPrintOfTheClickedRegion, LabelSelectedEvent i_CallbackFunction )
        {
            m_IdOfClickedRegion = i_RegionId;
            m_TypeOfPrintOfTheClickedRegion = i_TypeOfPrintOfTheClickedRegion;
            m_LabelChoicesMsgBox.gameObject.SetActive( true );
            OnLabelSelected = i_CallbackFunction;
        }

        public void StoreLabelChoice()
        {
            ePlotNames answer = ePlotNames.None;

            if( m_LabelChoicesMsgBox.ChoicesToggleGroup.AnyTogglesOn() )
            { 
                answer = ( (ePlotNames) int.Parse( (new List<Toggle>( m_LabelChoicesMsgBox.ChoicesToggleGroup.ActiveToggles() ))[ 0 ].gameObject.name ) );
            }

            OnLabelSelected?.Invoke( answer.ToString() );

            switch (m_TypeOfPrintOfTheClickedRegion)
            {
                case eFingerprintTypes.Known:
                    m_PlayerAnswersForStandardPrints[ m_IndexOfSelectedStandardPrint ][ m_IdOfClickedRegion - 1 ] = answer;
                    break;
                case eFingerprintTypes.Latent:
                    m_PlayerAnswersForQuestioned[ m_IdOfClickedRegion - 1 ] = answer;
                    break;
                default:
                    break;
            }

            m_LabelChoicesMsgBox.ChoicesToggleGroup.SetAllTogglesOff();
            m_LabelChoicesMsgBox.gameObject.SetActive( false );

            UpdateLabelCounters();

        }

        private void UpdateLabelCounters()
        {
            int counterForQuestioned = 0;
            int counterForStandard = 0;

            for (int i = 0; i < m_PlayerAnswersForStandardPrints[ m_IndexOfSelectedStandardPrint ].Length; i++)
            {
                if( m_PlayerAnswersForStandardPrints[ m_IndexOfSelectedStandardPrint ][ i ] != ePlotNames.None )
                    counterForStandard++;
            }
            m_StandardPercents[ m_IndexOfSelectedStandardPrint ] = ( (float) counterForStandard / (float) m_TotalNumOfPlots) * 100f;  
                    
            for (int i = 0; i < m_PlayerAnswersForQuestioned.Length; i++)
            {
                if( m_PlayerAnswersForQuestioned[ i ] != ePlotNames.None )
                    counterForQuestioned++;
            }
            
            // m_LabelCounterTextOnQuestioned.text = "Labeled: " + counterForQuestioned + "/" + m_TotalNumOfPlots.ToString();
            SetLabelCounterTextForQuestioned( counterForQuestioned );
            // m_LabelCounterTextOnStandard.text = "Labeled: " + counterForStandard + "/" + m_TotalNumOfPlots.ToString();
            SetLabelCounterTextForStandard( counterForStandard );

            // UpdateCandidatePercents();
        }

        public void ExpandWindow( bool i_IsLatent )
        {
            if( i_IsLatent )
            {
                m_LatentRT.anchoredPosition = Vector2.zero;

                m_LatentRT.sizeDelta = new Vector2( -70, -160 );
                m_LatentRT.anchorMin = Vector2.zero;
                m_LatentRT.anchorMax = Vector2.one;

                m_KnownRT.gameObject.SetActive( false );
            }
            else
            {
                m_KnownRT.anchoredPosition = Vector2.zero;
                m_KnownRT.sizeDelta = new Vector2( -70, -160 );
                m_KnownRT.anchorMin = Vector2.zero;
                m_KnownRT.anchorMax = Vector2.one;

                m_LatentRT.gameObject.SetActive(false);
            }

            m_CandidateList.gameObject.SetActive( false );
            m_RoundText.gameObject.SetActive( false );
            m_ConfirmButton.gameObject.SetActive( false );
        }

        public void RestoreDownWindow( bool i_IsLatent )
        {
            if( i_IsLatent )
            {
                m_LatentRT.anchoredPosition = m_DefaultAnchoredPosition_Latent;
                m_LatentRT.sizeDelta = m_DefaultSize_Latent;
                m_LatentRT.anchorMin = m_DefaultAnchoredMin_Latent;
                m_LatentRT.anchorMax = m_DefaultAnchoredMax_Latent;

                m_KnownRT.gameObject.SetActive( true );
            }
            else
            {
                m_KnownRT.anchoredPosition = m_DefaultAnchoredPosition_Known;
                m_KnownRT.sizeDelta = m_DefaultSize_Known;
                m_KnownRT.anchorMin = m_DefaultAnchoredMin_Known;
                m_KnownRT.anchorMax = m_DefaultAnchoredMax_Known;

                m_LatentRT.gameObject.SetActive(true);
            }
            m_CandidateList.gameObject.SetActive( true );
            m_RoundText.gameObject.SetActive( true );
            m_ConfirmButton.gameObject.SetActive( true );
        }

        private void SetLabelCounterTextForQuestioned( int i_Count )
        {
            m_LabelCounterTextOnQuestioned.text = "Labeled: " + i_Count + "/" + m_TotalNumOfPlots.ToString();
        }

        private void SetLabelCounterTextForStandard( int i_Count )
        {
            m_LabelCounterTextOnStandard.text = "Labeled: " + i_Count + "/" + m_TotalNumOfPlots.ToString();
        }
    }
}