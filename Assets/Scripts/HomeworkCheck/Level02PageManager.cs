using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Level02PageManager : MonoBehaviour
{
    public Level02HomeworkStateData stateData;

    [Header("Book Roots")]
    public GameObject closedHomeworkBook;
    public GameObject openBookRoot;
    public GameObject questionContent;
    public GameObject answerContent;
    public GameObject leftPageBlocker;
    public GameObject rightPageBlocker;

    [Header("Answers")]
    public string[] answerTexts = { "安静", "27", "B", "星期三", "蓝色", "12" };
    public GameObject[] answerHighlights;

    [Header("Question Blanks")]
    public TextMesh[] blankTexts;

    [Header("Writing")]
    public float writeCharacterInterval = 0.08f;

    [Header("Eraser")]
    public bool eraserSelected;
    public GameObject eraserHighlight;
    public GameObject eraserCursor;
    public Vector3 eraserCursorOffset = new Vector3(0.2f, -0.2f, 0f);

    private Coroutine[] writeRoutines;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!eraserSelected || eraserCursor == null)
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return;
        }

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = eraserCursor.transform.position.z;
        eraserCursor.transform.position = mouseWorld + eraserCursorOffset;
    }

    public void ResetView()
    {
        if (closedHomeworkBook != null)
        {
            closedHomeworkBook.SetActive(true);
        }

        if (openBookRoot != null)
        {
            openBookRoot.SetActive(false);
        }

        ClearHighlights();
        ClearBlanks();
        SetEraserSelected(false);
    }

    public void OpenHomework()
    {
        if (stateData == null)
        {
            return;
        }

        stateData.homeworkOpened = true;

        if (closedHomeworkBook != null)
        {
            closedHomeworkBook.SetActive(false);
        }

        if (openBookRoot != null)
        {
            openBookRoot.SetActive(true);
        }

        ShowQuestionPage();
    }

    public void ShowQuestionPage()
    {
        if (stateData == null || !stateData.homeworkOpened)
        {
            return;
        }

        stateData.currentFocus = HomeworkPageFocus.QuestionPage;
        SetActive(questionContent, true);
        SetActive(answerContent, false);
        SetActive(leftPageBlocker, false);
        SetActive(rightPageBlocker, true);
    }

    public void ShowAnswerPage()
    {
        if (stateData == null || !stateData.homeworkOpened)
        {
            return;
        }

        stateData.currentFocus = HomeworkPageFocus.AnswerPage;
        SetActive(questionContent, false);
        SetActive(answerContent, true);
        SetActive(leftPageBlocker, true);
        SetActive(rightPageBlocker, false);
        SetEraserSelected(false);
    }

    public void SelectAnswer(int answerIndex)
    {
        if (stateData == null || stateData.currentFocus != HomeworkPageFocus.AnswerPage)
        {
            return;
        }

        if (answerIndex < 0 || answerIndex >= answerTexts.Length)
        {
            return;
        }

        stateData.selectedAnswerIndex = answerIndex;
        SetEraserSelected(false);
        UpdateHighlights();
    }

    public void FillBlank(int questionIndex)
    {
        UseBlank(questionIndex);
    }

    public void UseBlank(int questionIndex)
    {
        if (eraserSelected)
        {
            EraseBlank(questionIndex);
            return;
        }

        WriteBlank(questionIndex);
    }

    public void SetEraserSelected(bool selected)
    {
        eraserSelected = selected;
        SetActive(eraserHighlight, eraserSelected);
        SetActive(eraserCursor, eraserSelected);
    }

    public void ToggleEraser()
    {
        if (stateData == null || stateData.currentFocus != HomeworkPageFocus.QuestionPage)
        {
            return;
        }

        SetEraserSelected(!eraserSelected);
    }

    public void EraseBlank(int questionIndex)
    {
        if (stateData == null || stateData.currentFocus != HomeworkPageFocus.QuestionPage)
        {
            return;
        }

        if (questionIndex < 0 || questionIndex >= stateData.filledAnswerIndices.Length)
        {
            return;
        }

        EnsureWriteRoutines();
        if (writeRoutines[questionIndex] != null)
        {
            StopCoroutine(writeRoutines[questionIndex]);
            writeRoutines[questionIndex] = null;
        }

        stateData.filledAnswerIndices[questionIndex] = -1;
        if (blankTexts != null && questionIndex < blankTexts.Length && blankTexts[questionIndex] != null)
        {
            blankTexts[questionIndex].text = "____";
        }

        SetEraserSelected(false);
    }

    private void WriteBlank(int questionIndex)
    {
        if (stateData == null || stateData.currentFocus != HomeworkPageFocus.QuestionPage)
        {
            return;
        }

        if (stateData.selectedAnswerIndex < 0)
        {
            return;
        }

        if (questionIndex < 0 || questionIndex >= stateData.filledAnswerIndices.Length)
        {
            return;
        }

        stateData.filledAnswerIndices[questionIndex] = stateData.selectedAnswerIndex;
        if (blankTexts != null && questionIndex < blankTexts.Length && blankTexts[questionIndex] != null)
        {
            EnsureWriteRoutines();
            if (writeRoutines[questionIndex] != null)
            {
                StopCoroutine(writeRoutines[questionIndex]);
            }

            writeRoutines[questionIndex] = StartCoroutine(WriteAnswerText(questionIndex, answerTexts[stateData.selectedAnswerIndex]));
        }
    }

    private IEnumerator WriteAnswerText(int questionIndex, string answerText)
    {
        TextMesh target = blankTexts[questionIndex];
        target.text = string.Empty;

        for (int i = 0; i < answerText.Length; i++)
        {
            target.text += answerText[i];
            yield return new WaitForSeconds(writeCharacterInterval);
        }

        writeRoutines[questionIndex] = null;
    }

    private void ClearHighlights()
    {
        if (answerHighlights == null)
        {
            return;
        }

        for (int i = 0; i < answerHighlights.Length; i++)
        {
            SetActive(answerHighlights[i], false);
        }
    }

    private void UpdateHighlights()
    {
        if (answerHighlights == null)
        {
            return;
        }

        for (int i = 0; i < answerHighlights.Length; i++)
        {
            SetActive(answerHighlights[i], i == stateData.selectedAnswerIndex);
        }
    }

    private void ClearBlanks()
    {
        if (blankTexts == null)
        {
            return;
        }

        for (int i = 0; i < blankTexts.Length; i++)
        {
            if (blankTexts[i] != null)
            {
                blankTexts[i].text = "____";
            }
        }
    }

    private void EnsureWriteRoutines()
    {
        if (writeRoutines == null || blankTexts == null || writeRoutines.Length != blankTexts.Length)
        {
            writeRoutines = new Coroutine[blankTexts != null ? blankTexts.Length : 0];
        }
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null)
        {
            target.SetActive(active);
        }
    }
}
