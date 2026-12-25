
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GoodEndingManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text characterName;
    public TMP_Text dialogueText;
    public Button continueButton;

    [Header("News Announcement")]
    public GameObject goodNewsImage;
    public Button newsContinueButton;
    public NewsPopupAnimation newsAnimation;

    private int currentLine = 0;
    private bool showingNews = false;

    private string[] dialogues =
    {
        "I've sent the recording and original evidence to the authorities.",

        "Now all that's left is to wait. I hope the truth is enough.",

        "Finally... we've uncovered the truth. All those hours of investigation were worth it."
    };

    void Start()
    {
        dialoguePanel.SetActive(true);
        goodNewsImage.SetActive(false);
        newsContinueButton.gameObject.SetActive(false);

        continueButton.onClick.AddListener(NextDialogue);
        newsContinueButton.onClick.AddListener(CloseNews);

        currentLine = 0;
        ShowDialogue();
    }

    void ShowDialogue()
    {
        characterName.text = "MAYA";
        dialogueText.text = dialogues[currentLine];
    }

    public void NextDialogue()
    {
        if (currentLine < 2)
        {
            currentLine++;

            if (currentLine == 2)
            {
                // Hide dialogue and show news
                dialoguePanel.SetActive(false);
                newsAnimation.PlayAnimation();
                newsContinueButton.gameObject.SetActive(true);
                showingNews = true;
            }
            else
            {
                ShowDialogue();
            }
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void CloseNews()
    {
        if (!showingNews) return;

        // Hide news and bring back Maya's dialogue
        goodNewsImage.SetActive(false);
        newsContinueButton.gameObject.SetActive(false);

        dialoguePanel.SetActive(true);

        ShowDialogue();

        showingNews = false;
    }
}
