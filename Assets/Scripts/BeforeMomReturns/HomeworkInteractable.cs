using UnityEngine;

public class HomeworkInteractable : InteractableObject
{
    public GameObject homeworkInDrawer;
    public GameObject homeworkOnDesk;
    public Transform homeworkTarget;

    private void Start()
    {
        if (homeworkOnDesk != null)
        {
            homeworkOnDesk.SetActive(false);
        }
    }

    public override void Interact()
    {
        if (stateData == null || !stateData.drawerOpened || stateData.homeworkPlaced)
        {
            return;
        }

        if (homeworkInDrawer != null)
        {
            homeworkInDrawer.SetActive(false);
        }
        if (homeworkOnDesk != null)
        {
            if (homeworkTarget != null)
            {
                homeworkOnDesk.transform.position = homeworkTarget.position;
                homeworkOnDesk.transform.rotation = homeworkTarget.rotation;
            }
            homeworkOnDesk.SetActive(true);
        }

        stateData.homeworkPlaced = true;
        if (uiManager != null)
        {
            uiManager.ShowHint("作业本放到桌面了。");
        }
    }
}
