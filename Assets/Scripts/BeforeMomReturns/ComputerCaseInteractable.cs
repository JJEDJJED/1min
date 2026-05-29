using UnityEngine;
using UnityEngine.EventSystems;

public class ComputerCaseInteractable : InteractableObject
{
    public float holdDuration = 1.2f;
    public ComputerScreenInteractable computerScreen;
    public GameObject computerScreenOn;
    public GameObject computerScreenBlack;

    private bool isHolding;
    private float holdTimer;

    private void Update()
    {
        if (!isHolding)
        {
            return;
        }

        holdTimer += Time.deltaTime;
        if (uiManager != null)
        {
            uiManager.ShowHint("长按关机中……");
        }

        if (holdTimer >= holdDuration)
        {
            ForceShutdown();
        }
    }

    protected virtual void OnMouseDown()
    {
        if (!CanInteract())
        {
            return;
        }

        isHolding = true;
        holdTimer = 0f;
    }

    protected virtual void OnMouseUp()
    {
        if (!isHolding)
        {
            return;
        }

        isHolding = false;
        holdTimer = 0f;
    }

    protected override void OnMouseUpAsButton()
    {
    }

    public override void Interact()
    {
    }

    private void ForceShutdown()
    {
        isHolding = false;
        holdTimer = 0f;

        if (stateData != null)
        {
            stateData.computerBlack = true;
            stateData.shutdownStep = 2;
        }

        if (computerScreen != null)
        {
            computerScreen.CompleteShutdown("长按电源键，电脑被强制关机了。");
            return;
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
            uiManager.ShowHint("长按电源键，电脑被强制关机了。");
        }
    }
}
