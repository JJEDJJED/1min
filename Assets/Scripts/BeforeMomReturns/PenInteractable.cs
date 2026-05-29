using UnityEngine;

public class PenInteractable : InteractableObject
{
    public GameObject penInDrawer;
    public GameObject penOnDesk;
    public Transform penTarget;

    private void Start()
    {
        if (penOnDesk != null)
        {
            penOnDesk.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || !stateData.drawerOpened || stateData.penPlaced)
        {
            return;
        }

        if (penInDrawer != null)
        {
            penInDrawer.SetActive(false);
        }
        if (penOnDesk != null)
        {
            if (penTarget != null)
            {
                penOnDesk.transform.position = penTarget.position;
                penOnDesk.transform.rotation = penTarget.rotation;
            }
            penOnDesk.SetActive(true);
        }

        stateData.penPlaced = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("笔也放到桌面了。");
        }
    }
}
