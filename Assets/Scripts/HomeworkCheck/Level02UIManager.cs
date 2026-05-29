using UnityEngine;
using UnityEngine.UI;

public class Level02UIManager : MonoBehaviour
{
    public GameObject hudCanvas;
    public GameObject resultCanvas;
    public Text timerText;
    public Text storyText;
    public Text resultTitleText;
    public Text resultReasonText;

    public void UpdateTimer(float time)
    {
        if (timerText == null)
        {
            return;
        }

        int seconds = Mathf.Max(0, Mathf.CeilToInt(time));
        timerText.text = "妈妈洗手中：" + seconds.ToString("00") + "s";
    }

    public void ShowResult(bool success, string reason)
    {
        if (resultCanvas != null)
        {
            resultCanvas.SetActive(true);
        }

        if (resultTitleText != null)
        {
            resultTitleText.text = success ? "作业蒙混过关" : "作业被发现了";
        }

        if (resultReasonText != null)
        {
            resultReasonText.text = success ? "妈妈检查时没有发现异常。" : reason;
        }
    }
}
