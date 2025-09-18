using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using TMPro;
using DG.Tweening;
using RGVA;

public class AnswerButton : MonoBehaviour
{
    public Answer AssignedAnswer;
    public Color ColorDefault;
    public Color ColorCorrect;
    public Color ColorWrong;

    private Sequence m_SelectSequence;

    [BoxGroup("References"), SerializeField, ReadOnly] private Button m_Button;
    [BoxGroup("References"), SerializeField, ReadOnly] private TextMeshProUGUI m_TMP;

    private void OnValidate()
    {
        SetRefs();
    }

    [BoxGroup("References"), Button] private void SetRefs()
    {
        m_Button = transform.GetComponent<Button>();
        m_TMP = transform.FindDeepChild<TextMeshProUGUI>("AnswerText");
    }

    //SCRIPT IS SUBSCRIBED TO BUTTON'S CLICK
    private void OnEnable()
    {
        QuizMaster.OnAnswerClick += OnQuizMasterAnswer;
        m_Button.onClick.AddListener(OnButtonPress);
    }

    private void OnDisable()
    {
        QuizMaster.OnAnswerClick -= OnQuizMasterAnswer;
        m_Button.onClick.RemoveListener(OnButtonPress);
    }

    //CALLED BY QUIZ MASTER TO ASSIGN AN ANSWER FROM THE QUESTION'S ARRAY OF ANSWERS
    public void SetAnswer(Answer i_Answer)
    {
        m_Button.targetGraphic.color = ColorDefault;
        transform.localScale = Vector3.one;

        m_TMP.text = i_Answer.AnswerText;
        gameObject.SetActive(true);
        i_Answer.IsAssigned = true;
        AssignedAnswer = i_Answer;
    }

    public void Reset()
    {
        gameObject.SetActive(false);
        AssignedAnswer = null;
    }

    //CALLED WHEN THE REFERENCED BUTTON IS PRESSED
    private void OnButtonPress()
    {
        m_Button.targetGraphic.color = AssignedAnswer.IsCorrect ? ColorCorrect : ColorWrong;

        m_SelectSequence = DOTween.Sequence();
        m_SelectSequence.Append(transform.DOScale(1.05f, .0725f));
        m_SelectSequence.Append(transform.DOScale(1f, .0725f));

        QuizMaster.Instance.VerifyAnswer(AssignedAnswer);
    }

    private void OnQuizMasterAnswer()
    {
        //m_Button.targetGraphic.color = AssignedAnswer.IsCorrect ? ColorCorrect : m_Button.targetGraphic.color;
    }
}
