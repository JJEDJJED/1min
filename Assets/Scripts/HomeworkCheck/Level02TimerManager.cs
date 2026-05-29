using System;
using UnityEngine;

public class Level02TimerManager : MonoBehaviour
{
    public float startTime = 45f;
    public float currentTime;
    public Level02UIManager uiManager;

    public event Action OnTimerEnd;

    private bool isRunning;

    private void Awake()
    {
        currentTime = startTime;
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        currentTime -= Time.deltaTime;
        if (uiManager != null)
        {
            uiManager.UpdateTimer(currentTime);
        }

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;
            if (uiManager != null)
            {
                uiManager.UpdateTimer(currentTime);
            }
            OnTimerEnd?.Invoke();
        }
    }

    public void StartTimer()
    {
        currentTime = startTime;
        isRunning = true;
        if (uiManager != null)
        {
            uiManager.UpdateTimer(currentTime);
        }
    }

    public void StopTimer()
    {
        isRunning = false;
    }
}
