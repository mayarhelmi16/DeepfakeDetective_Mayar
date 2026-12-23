
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndingDialogueManager : MonoBehaviour
{
    public GameObject endingDialoguePanel;
    public TMP_Text characterName;
    public TMP_Text dialogueText;

    private int currentLine = 0;

    private string[] names =
    {
        "MAYA",
        "MAYA",
        "MAYA",
        "NEWS",
        "MAYA"
    };

    private string[] dialogues =
    {
        "The backup server is unlocked!",
        "These are the original files. Now I can finally prove what happened.",
        "It's time to publish the truth.",
        "BREAKING: Deepfake Creator Exposed Following Investigation.",
        "The truth is finally out."
    };

    void Start()
    {
        endingDialoguePanel.SetActive(false);
    }

    public void ShowEndingDialogue()
    {
        currentLine = 0;
        endingDialoguePanel.SetActive(true);
        ShowCurrentLine();
    }

    public void NextDialogue()
    {
        currentLine++;

        if (currentLine < dialogues.Length)
        {
            ShowCurrentLine();
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    private void ShowCurrentLine()
    {
        characterName.text = names[currentLine];
        dialogueText.text = dialogues[currentLine];
    }
}
