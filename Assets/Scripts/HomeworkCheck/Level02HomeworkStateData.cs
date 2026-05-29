using UnityEngine;

public enum HomeworkPageFocus
{
    Closed,
    QuestionPage,
    AnswerPage,
    Result
}

public class Level02HomeworkStateData : MonoBehaviour
{
    public bool homeworkOpened;
    public HomeworkPageFocus currentFocus = HomeworkPageFocus.Closed;
    public int selectedAnswerIndex = -1;
    public int[] filledAnswerIndices = { -1, -1, -1, -1, -1, -1 };

    public void ResetState()
    {
        homeworkOpened = false;
        currentFocus = HomeworkPageFocus.Closed;
        selectedAnswerIndex = -1;

        if (filledAnswerIndices == null || filledAnswerIndices.Length != 6)
        {
            filledAnswerIndices = new[] { -1, -1, -1, -1, -1, -1 };
        }

        for (int i = 0; i < filledAnswerIndices.Length; i++)
        {
            filledAnswerIndices[i] = -1;
        }
    }
}
