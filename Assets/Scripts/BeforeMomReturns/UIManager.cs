using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Canvas Roots")]
    public GameObject hudCanvas;
    public GameObject computerCanvas;
    public GameObject resultCanvas;

    [Header("Text")]
    public Text timerText;
    public Text hintText;
    public Text desktopHintText;
    public Text resultTitleText;
    public Text resultReasonText;

    [Header("Result Visual")]
    public Image resultImage;

    public void ShowComputerUI()
    {
        if (computerCanvas != null)
        {
            computerCanvas.SetActive(true);
        }
    }

    public void HideComputerUI()
    {
        if (computerCanvas != null)
        {
            computerCanvas.SetActive(false);
        }
    }

    public void ShowHint(string message)
    {
        if (hintText != null)
        {
            hintText.text = message;
        }
    }

    public void ShowResult(bool success, string reason)
    {
        ShowResult(success, reason, null);
    }

    public void ShowResult(bool success, string reason, Sprite resultSprite)
    {
        if (resultCanvas != null)
        {
            resultCanvas.SetActive(true);
        }

        if (resultTitleText != null)
        {
            resultTitleText.text = success ? "成功蒙混过关" : "被妈妈发现了";
        }

        if (resultReasonText != null)
        {
            resultReasonText.text = success ? "妈妈没有发现你刚刚在玩游戏。" : reason;
        }

        if (resultImage != null)
        {
            resultImage.sprite = resultSprite;
            resultImage.enabled = resultSprite != null;
        }
    }

    public void UpdateTimer(float time)
    {
        if (timerText == null)
        {
            return;
        }

        int seconds = Mathf.Max(0, Mathf.CeilToInt(time));
        timerText.text = seconds.ToString("00") + "s";
    }
}
