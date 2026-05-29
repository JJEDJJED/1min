using UnityEngine;

public class KeyboardInteractable : InteractableObject
{
    public GameObject keyboardMessy;
    public GameObject keyboardFixed;

    private void Start()
    {
        if (keyboardMessy != null)
        {
            keyboardMessy.SetActive(true);
        }
        if (keyboardFixed != null)
        {
            keyboardFixed.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || stateData.keyboardFixed)
        {
            return;
        }

        if (keyboardMessy != null)
        {
            keyboardMessy.SetActive(false);
        }
        if (keyboardFixed != null)
        {
            keyboardFixed.SetActive(true);
        }

        stateData.keyboardFixed = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("键盘摆正了。");
        }
    }
}
