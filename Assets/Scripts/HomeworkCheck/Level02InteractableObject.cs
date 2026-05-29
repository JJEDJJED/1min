using UnityEngine;
using UnityEngine.EventSystems;

public class Level02InteractableObject : MonoBehaviour
{
    public Level02HomeworkStateData stateData;

    protected virtual bool CanInteract()
    {
        if (stateData != null && stateData.currentFocus == HomeworkPageFocus.Result)
        {
            return false;
        }

        return EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
    }

    protected virtual void OnMouseUpAsButton()
    {
        if (CanInteract())
        {
            Interact();
        }
    }

    public virtual void Interact()
    {
    }
}
