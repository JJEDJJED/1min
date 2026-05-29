public class AnswerOptionInteractable : Level02InteractableObject
{
    public Level02PageManager pageManager;
    public int answerIndex;

    public override void Interact()
    {
        if (pageManager != null)
        {
            pageManager.SelectAnswer(answerIndex);
        }
    }
}
