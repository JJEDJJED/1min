using UnityEngine;

public enum FailCondition
{
    None,
    ComputerStillOn,
    CurtainNotDown,
    CurtainLeaksComputerLight,
    CaseNotCooled,
    StudySetupMissing,
    KeyboardMouseMessy,
    DrinkNotRemoved,
    LiquidNotCleaned,
    Unknown
}

[System.Serializable]
public class FailConditionVisual
{
    public FailCondition condition;
    public Sprite resultSprite;
}

public class TaskManager : MonoBehaviour
{
    public GameStateData stateData;

    [Header("Failure Visuals")]
    public FailConditionVisual[] failureVisuals;

    public bool IsLevelComplete()
    {
        return stateData != null
            && stateData.computerBlack
            && stateData.curtainDown
            && stateData.curtainValid
            && stateData.fanAimedAtCase
            && stateData.caseCooled
            && stateData.homeworkPlaced
            && stateData.penPlaced
            && stateData.keyboardFixed
            && stateData.mouseFixed
            && stateData.drinkRemoved
            && stateData.liquidCleaned;
    }

    public string GetFailReason()
    {
        switch (GetFailCondition())
        {
            case FailCondition.CurtainLeaksComputerLight:
                return "帘子后面透着电脑屏幕的光。";
            case FailCondition.ComputerStillOn:
                return "电脑还亮着。";
            case FailCondition.CurtainNotDown:
                return "电脑帘子还没有拉下。";
            case FailCondition.CaseNotCooled:
                return "机箱还没有降温。";
            case FailCondition.StudySetupMissing:
                return "桌面不像是在学习。";
            case FailCondition.KeyboardMouseMessy:
                return "键盘鼠标还很乱。";
            case FailCondition.DrinkNotRemoved:
                return "桌上的饮料还没拿走。";
            case FailCondition.LiquidNotCleaned:
                return "桌上还有饮料渍。";
            default:
                return "妈妈发现了异常。";
        }
    }

    public FailCondition GetFailCondition()
    {
        if (stateData == null)
        {
            return FailCondition.Unknown;
        }

        if (stateData.curtainDown && !stateData.curtainValid)
        {
            return FailCondition.CurtainLeaksComputerLight;
        }

        if (!stateData.computerBlack)
        {
            return FailCondition.ComputerStillOn;
        }

        if (!stateData.curtainDown)
        {
            return FailCondition.CurtainNotDown;
        }

        if (!stateData.fanAimedAtCase || !stateData.caseCooled)
        {
            return FailCondition.CaseNotCooled;
        }

        if (!stateData.homeworkPlaced || !stateData.penPlaced)
        {
            return FailCondition.StudySetupMissing;
        }

        if (!stateData.keyboardFixed || !stateData.mouseFixed)
        {
            return FailCondition.KeyboardMouseMessy;
        }

        if (!stateData.drinkRemoved)
        {
            return FailCondition.DrinkNotRemoved;
        }

        if (!stateData.liquidCleaned)
        {
            return FailCondition.LiquidNotCleaned;
        }

        return FailCondition.Unknown;
    }

    public Sprite GetFailSprite()
    {
        FailCondition condition = GetFailCondition();
        if (failureVisuals == null)
        {
            return null;
        }

        for (int i = 0; i < failureVisuals.Length; i++)
        {
            FailConditionVisual visual = failureVisuals[i];
            if (visual != null && visual.condition == condition)
            {
                return visual.resultSprite;
            }
        }

        return null;
    }
}
