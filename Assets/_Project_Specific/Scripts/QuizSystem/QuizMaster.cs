using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using RGVA;
using Sirenix.OdinInspector;
using TMPro;
using DG.Tweening;

public class QuizMaster : Singleton<QuizMaster>
{
    public delegate void QuizEvent();
    public static QuizEvent OnQuizStart;
    public static QuizEvent OnQuizEnd;
    public static QuizEvent OnQuizRetake;
    public static QuizEvent OnQuizQuit;
    public static QuizEvent OnAnswerClick;
    public static QuizEvent OnAnswerNext;

    public int CurrentQuestion;
    public int CorrectAnswer;
    public QuestionScriptable[] Questions;

    private Sequence m_StartSequence;
    private Sequence m_AnswerSequence;
    private Sequence m_SummarySequence;

    [FoldoutGroup("References"), SerializeField, ReadOnly] private TextMeshProUGUI m_QuestionText;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private TextMeshProUGUI m_SummaryCorrect;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private TextMeshProUGUI m_SummaryPerfect;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private AnswerButton[] m_Buttons;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private Button m_StartButton;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private Button m_RetryButton;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private Button m_QuitButton;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private CanvasGroup m_StartButtonGroup;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private CanvasGroup m_QuizProperGroup;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private CanvasGroup m_QuizSummaryGroup;
    [FoldoutGroup("References"), SerializeField, ReadOnly] private Image m_SummaryRadial;

    private void OnValidate()
    {
        SetRefs();
    }

    private void OnEnable()
    {
        SetQuestion();
        m_StartButton.onClick.AddListener(OnStartButtonClick);
        m_SummaryPerfect.text = Questions.Length.ToString();
    }

    public override void OnDisable()
    {
        m_StartButton.onClick.RemoveListener(OnStartButtonClick);
    }

    [FoldoutGroup("References"), Button] private void SetRefs()
    {
        m_QuestionText = transform.FindDeepChild<TextMeshProUGUI>("QuestionText");
        m_SummaryCorrect = transform.FindDeepChild<TextMeshProUGUI>("Correct");
        m_SummaryPerfect = transform.FindDeepChild<TextMeshProUGUI>("Perfect");
        m_Buttons = GetComponentsInChildren<AnswerButton>(true);
        m_StartButton = transform.FindDeepChild<Button>("StartButton");
        m_RetryButton = transform.FindDeepChild<Button>("Retake");
        m_QuitButton = transform.FindDeepChild<Button>("Quit");
        m_StartButtonGroup = transform.FindDeepChild<CanvasGroup>("StartButton");
        m_QuizProperGroup = transform.FindDeepChild<CanvasGroup>("QuizProper");
        m_QuizSummaryGroup = transform.FindDeepChild<CanvasGroup>("QuizSummary");
        m_SummaryRadial = transform.FindDeepChild<Image>("Fill");
    }

    [Button]
    public void SetQuestion()
    {
        for (int i = 0; i < m_Buttons.Length; i++)
        {
            m_Buttons[i].Reset();
        }

        QuestionScriptable question = Instantiate(Questions[CurrentQuestion]);
        m_QuestionText.text = question.Message;

        for (int i = 0; i < question.Answers.Length; i++)
        {
            //RANDOMIZE ANSWER POSITIONS
            //int randomAnswer = Random.Range(0, Questions[CurrentQuestion].Answers.Length);
            //if (Questions[CurrentQuestion].Answers[randomAnswer].IsAssigned)
            //{
            //    i--;
            //    continue;
            //}
            m_Buttons[i].SetAnswer(question.Answers[i]);
        }
    }

    //CALLED BY ANSWER BUTTON SCRIPT
    public void VerifyAnswer(Answer i_Answer)
    {
        OnAnswerClick?.Invoke();

        if (i_Answer.IsCorrect)
        {
            CorrectAnswer++;
            m_SummaryCorrect.text = CorrectAnswer.ToString();
        }

        m_QuizProperGroup.interactable = false;
        m_QuizProperGroup.blocksRaycasts = false;

        m_AnswerSequence = DOTween.Sequence();
        m_AnswerSequence.AppendInterval(.35f);
        m_AnswerSequence.Append(m_QuizProperGroup.DOFade(0f, .25f));
        m_AnswerSequence.AppendCallback(IncrementQuestion);
        
    }

    private void IncrementQuestion()
    {
        CurrentQuestion++;
        //IF END OF QUESTIONS.
        if (CurrentQuestion >= Questions.Length)
        {
            //END THE QUIZ
            m_SummaryRadial.fillAmount = 0f;
            OnQuizEnd?.Invoke();
            m_SummarySequence = DOTween.Sequence();
            m_SummarySequence.Append(m_QuizSummaryGroup.DOFade(1f, .55f));
            m_AnswerSequence.AppendCallback(() => {
                m_QuizSummaryGroup.interactable = true;
                m_QuizSummaryGroup.blocksRaycasts = true;
            });

            float fill = CorrectAnswer / (float)Questions.Length;

            m_SummarySequence.Append(m_SummaryRadial.DOFillAmount(fill, 1f).SetEase(Ease.InOutSine));
        }
        else
        {
            //ELSE IF NOT END OF QUESTIONS, GO TO NEXT QUESTION
            SetQuestion();

            m_AnswerSequence = DOTween.Sequence();
            m_AnswerSequence.Append(m_QuizProperGroup.DOFade(1f, .25f));
            m_AnswerSequence.AppendCallback(() => {

                OnAnswerNext?.Invoke();
                m_QuizProperGroup.interactable = true;
                m_QuizProperGroup.blocksRaycasts = true;
            });
        }
    }

    private void OnStartButtonClick()
    {
        OnQuizStart?.Invoke();

        m_StartSequence = DOTween.Sequence();
        m_StartSequence.Append(m_StartButtonGroup.DOFade(0f, .15f));
        m_StartSequence.Append(m_QuizProperGroup.DOFade(1f, .15f).OnComplete(()=> {
            m_QuizProperGroup.interactable = true;
            m_QuizProperGroup.blocksRaycasts = true;
        }));
    }

    private void OnRetryButtonClick()
    {

    }

    private void OnQuitButtonclick()
    {

    }
}
