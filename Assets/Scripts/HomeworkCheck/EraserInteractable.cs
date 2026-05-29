public class EraserInteractable : Level02InteractableObject
{
    public Level02PageManager pageManager;

    public override void Interact()
    {
        if (pageManager != null)
        {
            pageManager.ToggleEraser();
        }
    }
}
