using UnityEngine;

public enum Level02FailCondition
{
    None,
    HomeworkNotOpened,
    OnAnswerPage,
    BlanksRemaining,
    WrongAnswers,
    Unknown
}

public class Level02TaskManager : MonoBehaviour
{
    public Level02HomeworkStateData stateData;
    public int[] correctAnswerIndices = { 0, 1, 2, 3, 4, 5 };

    public bool IsLevelComplete()
    {
        if (stateData == null || !stateData.homeworkOpened)
        {
            return false;
        }

        if (stateData.currentFocus != HomeworkPageFocus.QuestionPage)
        {
            return false;
        }

        if (stateData.filledAnswerIndices == null || correctAnswerIndices == null)
        {
            return false;
        }

        for (int i = 0; i < correctAnswerIndices.Length; i++)
        {
            if (i >= stateData.filledAnswerIndices.Length)
            {
                return false;
            }

            if (stateData.filledAnswerIndices[i] != correctAnswerIndices[i])
            {
                return false;
            }
        }

        return true;
    }

    public Level02FailCondition GetFailCondition()
    {
        if (stateData == null)
        {
            return Level02FailCondition.Unknown;
        }

        if (!stateData.homeworkOpened)
        {
            return Level02FailCondition.HomeworkNotOpened;
        }

        if (stateData.currentFocus == HomeworkPageFocus.AnswerPage)
        {
            return Level02FailCondition.OnAnswerPage;
        }

        if (stateData.filledAnswerIndices == null)
        {
            return Level02FailCondition.BlanksRemaining;
        }

        for (int i = 0; i < stateData.filledAnswerIndices.Length; i++)
        {
            if (stateData.filledAnswerIndices[i] < 0)
            {
                return Level02FailCondition.BlanksRemaining;
            }
        }

        if (!IsLevelComplete())
        {
            return Level02FailCondition.WrongAnswers;
        }

        return Level02FailCondition.Unknown;
    }

    public string GetFailReason()
    {
        switch (GetFailCondition())
        {
            case Level02FailCondition.HomeworkNotOpened:
                return "你根本没开始写作业。";
            case Level02FailCondition.OnAnswerPage:
                return "妈妈回来时，你还翻在答案页。";
            case Level02FailCondition.BlanksRemaining:
                return "作业还有空着的题。";
            case Level02FailCondition.WrongAnswers:
                return "答案抄错了，妈妈一眼看出来。";
            default:
                return "妈妈发现作业有问题。";
        }
    }
}
