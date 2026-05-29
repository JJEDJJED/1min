using UnityEngine;
using UnityEngine.SceneManagement;

public class Level02GameManager : MonoBehaviour
{
    public Level02HomeworkStateData stateData;
    public Level02TimerManager timerManager;
    public Level02TaskManager taskManager;
    public Level02UIManager uiManager;
    public Level02PageManager pageManager;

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
        }

        if (pageManager != null)
        {
            pageManager.ResetView();
        }

        if (uiManager != null)
        {
            if (uiManager.hudCanvas != null)
            {
                uiManager.hudCanvas.SetActive(true);
            }

            if (uiManager.resultCanvas != null)
            {
                uiManager.resultCanvas.SetActive(false);
            }

            if (uiManager.storyText != null)
            {
                uiManager.storyText.text = "妈妈：我洗个手，等会来检查你作业。";
            }
        }

        if (timerManager != null)
        {
            timerManager.StartTimer();
        }
    }

    public void EndGame()
    {
        if (stateData != null)
        {
            stateData.currentFocus = HomeworkPageFocus.Result;
        }

        if (timerManager != null)
        {
            timerManager.StopTimer();
        }

        bool success = taskManager != null && taskManager.IsLevelComplete();
        string reason = success ? string.Empty : (taskManager != null ? taskManager.GetFailReason() : "妈妈发现作业有问题。");

        if (uiManager != null)
        {
            uiManager.ShowResult(success, reason);
        }
    }

    public void RestartLevel()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
}
