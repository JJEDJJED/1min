public class HomeworkFocusZone : Level02InteractableObject
{
    public Level02PageManager pageManager;
    public HomeworkPageFocus targetFocus = HomeworkPageFocus.QuestionPage;

    public override void Interact()
    {
        if (pageManager == null)
        {
            return;
        }

        if (targetFocus == HomeworkPageFocus.QuestionPage)
        {
            pageManager.ShowQuestionPage();
        }
        else if (targetFocus == HomeworkPageFocus.AnswerPage)
        {
            pageManager.ShowAnswerPage();
        }
    }
}
