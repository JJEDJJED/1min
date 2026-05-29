using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameStateData stateData;
    public TimerManager timerManager;
    public TaskManager taskManager;
    public UIManager uiManager;

    private void OnEnable()
    {
        if (timerManager != null)
        {
            timerManager.OnTimerEnd += EndGame;
        }
    }

    private void OnDisable()
    {
        if (timerManager != null)
        {
            timerManager.OnTimerEnd -= EndGame;
        }
    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        if (stateData != null)
        {
            stateData.ResetState();
            stateData.currentGameState = GameFlowState.Playing;
        }

        if (uiManager != null)
        {
            uiManager.HideComputerUI();
            if (uiManager.resultCanvas != null)
            {
                uiManager.resultCanvas.SetActive(false);
            }
            if (uiManager.hudCanvas != null)
            {
                uiManager.hudCanvas.SetActive(true);
            }
            uiManager.ShowHint("门铃响了！一分钟内整理现场。");
        }

        if (timerManager != null)
        {
            timerManager.StartTimer();
        }
    }

    public void EnterComputerView()
    {
        if (stateData == null || stateData.currentGameState == GameFlowState.Result)
        {
            return;
        }

        stateData.currentGameState = GameFlowState.ComputerView;
        if (uiManager != null)
        {
            uiManager.ShowComputerUI();
        }
    }

    public void ExitComputerView()
    {
        if (stateData == null || stateData.currentGameState == GameFlowState.Result)
        {
            return;
        }

        stateData.currentGameState = GameFlowState.Playing;
        if (uiManager != null)
        {
            uiManager.HideComputerUI();
        }
    }

    public void EndGame()
    {
        if (stateData != null)
        {
            stateData.currentGameState = GameFlowState.Result;
        }

        if (timerManager != null)
        {
            timerManager.StopTimer();
        }

        if (uiManager != null)
        {
            uiManager.HideComputerUI();
        }

        bool success = taskManager != null && taskManager.IsLevelComplete();
        string reason = success ? string.Empty : (taskManager != null ? taskManager.GetFailReason() : "妈妈发现了异常。");
        Sprite resultSprite = success || taskManager == null ? null : taskManager.GetFailSprite();
        if (uiManager != null)
        {
            uiManager.ShowResult(success, reason, resultSprite);
        }
    }

    public void RestartLevel()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
}
