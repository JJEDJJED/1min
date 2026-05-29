public class QuestionBlankInteractable : Level02InteractableObject
{
    public Level02PageManager pageManager;
    public int questionIndex;

    public override void Interact()
    {
        if (pageManager != null)
        {
            pageManager.UseBlank(questionIndex);
        }
    }
}
