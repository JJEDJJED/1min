using UnityEngine;

public enum GameFlowState
{
    Ready,
    Playing,
    ComputerView,
    Result
}

public class GameStateData : MonoBehaviour
{
    [Header("Computer")]
    public bool computerBlack;
    public bool curtainDown;
    public bool curtainValid;
    public bool fanAimedAtCase;
    public bool caseCooled;

    [Header("Desk")]
    public bool drawerOpened;
    public bool homeworkPlaced;
    public bool penPlaced;
    public bool keyboardFixed;
    public bool mouseFixed;
    public bool drinkRemoved;
    public bool liquidCleaned;

    [Header("Flow")]
    public int shutdownStep;
    public GameFlowState currentGameState = GameFlowState.Ready;

    public void ResetState()
    {
        computerBlack = false;
        curtainDown = false;
        curtainValid = false;
        fanAimedAtCase = false;
        caseCooled = false;
        drawerOpened = false;
        homeworkPlaced = false;
        penPlaced = false;
        keyboardFixed = false;
        mouseFixed = false;
        drinkRemoved = false;
        liquidCleaned = false;
        shutdownStep = 0;
        currentGameState = GameFlowState.Ready;
    }
}
