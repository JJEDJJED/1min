using UnityEngine;

public class ComputerScreenInteractable : InteractableObject
{
    public GameManager gameManager;
    public GameObject computerScreenOn;
    public GameObject computerScreenBlack;

    private void Start()
    {
        if (computerScreenOn != null)
        {
            computerScreenOn.SetActive(true);
        }
        if (computerScreenBlack != null)
        {
            computerScreenBlack.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData != null && stateData.computerBlack)
        {
            if (uiManager != null)
            {
                uiManager.ShowHint("电脑已经黑屏了。");
            }
            return;
        }

        if (gameManager != null)
        {
            gameManager.EnterComputerView();
        }
    }

    public void OnShutdownButtonPressed()
    {
        if (stateData == null)
        {
            return;
        }

        if (stateData.shutdownStep == 0)
        {
            stateData.shutdownStep = 1;
            if (uiManager != null)
            {
                if (uiManager.desktopHintText != null)
                {
                    uiManager.desktopHintText.text = "正在关机……但好像还没完全关闭。";
                }
                uiManager.ShowHint("第一次关机没有完全成功。回房间再确认一次。");
            }
            return;
        }

        if (stateData.shutdownStep == 1)
        {
            CompleteShutdown("电脑终于黑屏了。");
        }
    }

    public void CompleteShutdown(string hint)
    {
        if (stateData != null)
        {
            stateData.shutdownStep = 2;
            stateData.computerBlack = true;
        }

        if (computerScreenOn != null)
        {
            computerScreenOn.SetActive(false);
        }
        if (computerScreenBlack != null)
        {
            computerScreenBlack.SetActive(true);
        }
        if (uiManager != null)
        {
            uiManager.ShowHint(hint);
        }
        if (gameManager != null)
        {
            gameManager.ExitComputerView();
        }
    }
}
