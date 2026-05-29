using UnityEngine;

public class CurtainInteractable : InteractableObject
{
    public GameObject curtainUp;
    public GameObject curtainDown;

    private void Start()
    {
        if (curtainUp != null)
        {
            curtainUp.SetActive(true);
        }
        if (curtainDown != null)
        {
            curtainDown.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || stateData.curtainDown)
        {
            return;
        }

        if (curtainUp != null)
        {
            curtainUp.SetActive(false);
        }
        if (curtainDown != null)
        {
            curtainDown.SetActive(true);
        }

        stateData.curtainDown = true;
        stateData.curtainValid = stateData.computerBlack;

        if (uiManager != null)
        {
            uiManager.ShowHint(stateData.curtainValid ? "帘子拉下了，电脑光也藏住了。" : "帘子拉下了，但里面还有光。");
        }
    }
}
