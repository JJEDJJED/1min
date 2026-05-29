using UnityEngine;

public class MouseInteractable : InteractableObject
{
    public GameObject mouseMessy;
    public GameObject mouseFixed;

    private void Start()
    {
        if (mouseMessy != null)
        {
            mouseMessy.SetActive(true);
        }
        if (mouseFixed != null)
        {
            mouseFixed.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || stateData.mouseFixed)
        {
            return;
        }

        if (mouseMessy != null)
        {
            mouseMessy.SetActive(false);
        }
        if (mouseFixed != null)
        {
            mouseFixed.SetActive(true);
        }

        stateData.mouseFixed = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("鼠标也摆正了。");
        }
    }
}
