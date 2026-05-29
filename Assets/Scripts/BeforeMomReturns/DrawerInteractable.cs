using UnityEngine;

public class DrawerInteractable : InteractableObject
{
    public GameObject drawerClosed;
    public GameObject drawerOpen;
    public GameObject homeworkInDrawer;
    public GameObject penInDrawer;

    private void Start()
    {
        if (drawerClosed != null)
        {
            drawerClosed.SetActive(true);
        }
        if (drawerOpen != null)
        {
            drawerOpen.SetActive(false);
        }
        if (homeworkInDrawer != null)
        {
            homeworkInDrawer.SetActive(false);
        }
        if (penInDrawer != null)
        {
            penInDrawer.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || stateData.drawerOpened)
        {
            return;
        }

        if (drawerClosed != null)
        {
            drawerClosed.SetActive(false);
        }
        if (drawerOpen != null)
        {
            drawerOpen.SetActive(true);
        }
        if (homeworkInDrawer != null)
        {
            homeworkInDrawer.SetActive(true);
        }
        if (penInDrawer != null)
        {
            penInDrawer.SetActive(true);
        }

        stateData.drawerOpened = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("抽屉打开了，作业本和笔露出来了。");
        }
    }
}
