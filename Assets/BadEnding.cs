
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class BadEndingManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text characterName;
    public TMP_Text dialogueText;
    public Button continueButton;

    [Header("Bad News Announcement")]
    public GameObject badNewsImage;
    public Button newsContinueButton;
    public NewsPopupAnimation newsAnimation;

    [Header("Error Popup")]
    public GameObject errorPopup;
    public string previousScene; 

    private int currentLine = 0;
    private bool showingNews = false;

    private string[] dialogues =
    {
        "I thought accepting his offer would make everything easier. I never expected him to turn against me.",

        "Before I could do anything, the evidence was twisted against me. He made sure I would take the blame.",

        "I was so close to uncovering the truth... and now I've become part of the very story I wanted to expose."
    };

    void Start()
    {
        dialoguePanel.SetActive(true);
        badNewsImage.SetActive(false);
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

    void PopupError(){

    }

    public void NextDialogue()
    {
        if (currentLine < 2)
        {
            currentLine++;

            if (currentLine == 2)
            {
                // Hide dialogue and show bad ending news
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
             errorPopup.SetActive(true);
             errorPopup.transform.SetAsLastSibling(); 
        }
    }

    public void CloseNews()
    {
        if (!showingNews) return;

        // Hide news and show Maya's final dialogue
        badNewsImage.SetActive(false);
        newsContinueButton.gameObject.SetActive(false);

        dialoguePanel.SetActive(true);
        ShowDialogue();

        showingNews = false;
    }
    public void PressYes()
    {
        SceneManager.LoadScene(previousScene);
    }

    public void PressNo()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
