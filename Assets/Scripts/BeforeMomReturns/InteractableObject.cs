using UnityEngine;
using UnityEngine.EventSystems;

public class InteractableObject : MonoBehaviour
{
    public GameStateData stateData;
    public UIManager uiManager;

    protected virtual bool CanInteract()
    {
        if (stateData != null && stateData.currentGameState != GameFlowState.Playing)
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
