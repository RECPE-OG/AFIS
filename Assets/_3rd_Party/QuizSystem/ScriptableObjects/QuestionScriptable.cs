using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Question", menuName = "QuizSystem/Question", order = 1)]
public class QuestionScriptable : ScriptableObject
{
    public string Message;
    public Answer[] Answers;

    public QuestionScriptable(string i_Message, Answer[] i_Answers)
    {
        Message = i_Message;
        Answers = i_Answers;
    }
}
